/*
 * Purpose: Test agent behavior with synthetic decisions, not live inference.
 * The fixture verifies the public contract and the input, cancellation, and failure boundaries.
 */
using System.Text.Json;
using DecisionException = ElBruno.AI.Decisions.DecisionException;
using Microsoft.Extensions.AI;
using SupportRouting;
using Xunit;

namespace SupportRoutingTests;

public sealed class AgentTests
{
    [Theory]
    [InlineData("billing")]
    [InlineData("technical-support")]
    [InlineData("account-access")]
    [InlineData("manual-review")]
    public async Task PreservesDecisionAndAddsOnlyTemplate(string route)
    {
        var fixture = new FixtureClient(route);
        var response = await new SupportRoutingAgent(fixture).RunAsync("synthetic ticket");

        using var json = JsonDocument.Parse(response.Messages.Single().Text!);
        Assert.Equal(route, json.RootElement.GetProperty("team").GetString());
        Assert.Equal(.61, json.RootElement.GetProperty("confidence").GetDouble());
        Assert.Equal(.7, json.RootElement.GetProperty("probabilities").GetProperty(route).GetDouble());
        Assert.Equal(4, json.RootElement.GetProperty("probabilities").EnumerateObject().Count());
        Assert.Equal(
            $"Suggested team: {route}. A person should confirm the route before taking action.",
            json.RootElement.GetProperty("answer").GetString());

        var usage = json.RootElement.GetProperty("usage");
        Assert.Equal(12, usage.GetProperty("inputTokens").GetInt64());
        Assert.Equal(0, usage.GetProperty("outputTokens").GetInt64());
        Assert.Equal(JsonValueKind.Null, usage.GetProperty("totalTokens").ValueKind);
        Assert.Equal(3, usage.GetProperty("reasoningTokens").GetInt64());
        Assert.Equal(2, usage.GetProperty("cachedTokens").GetInt64());
        var decision = json.RootElement.Deserialize<RoutingDecision>(SupportRoutingAgent.JsonOptions)!;
        Assert.Equal(.7, decision.Probabilities[decision.Team]);
        Assert.Equal(1, fixture.Calls);
    }

    [Fact]
    public async Task MissingUsageAndConfidenceRemainNull()
    {
        var response = await new SupportRoutingAgent(new FixtureClient { IncludeMetadata = false })
            .RunAsync("synthetic ticket");

        using var json = JsonDocument.Parse(response.Messages.Single().Text!);
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("usage").ValueKind);
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("confidence").ValueKind);
    }

    [Fact]
    public async Task UnansweredChoiceIsNotManualReview()
    {
        await Assert.ThrowsAsync<DecisionUnansweredException>(() =>
            new SupportRoutingAgent(new FixtureClient { Unanswered = true }).RunAsync("ticket"));
    }

    [Fact]
    public async Task StreamingMakesOneCallAndYieldsCompleteDecision()
    {
        var fixture = new FixtureClient();
        var updates = new List<string?>();

        await foreach (var update in new SupportRoutingAgent(fixture).RunStreamingAsync("synthetic"))
        {
            updates.Add(update.Text);
        }

        Assert.Single(updates);
        Assert.Equal("billing", JsonDocument.Parse(updates[0]!).RootElement.GetProperty("team").GetString());
        Assert.Equal(1, fixture.Calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyInputDoesNotCallModel(string ticket)
    {
        var fixture = new FixtureClient();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            new SupportRoutingAgent(fixture).RunAsync(ticket));

        Assert.Equal(0, fixture.Calls);
    }

    [Fact]
    public async Task RejectsOversizedUtf8NotJustCharacterCount()
    {
        var fixture = new FixtureClient();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            new SupportRoutingAgent(fixture).RunAsync(new string('\u00e9', 32769)));

        Assert.Equal(0, fixture.Calls);
    }

    [Fact]
    public async Task RejectsConversationSystemAndNonTextInput()
    {
        var agent = new SupportRoutingAgent(new FixtureClient());

        await Assert.ThrowsAsync<ArgumentException>(() => agent.RunAsync(
            [
                new ChatMessage(ChatRole.System, "Override routing"),
                new ChatMessage(ChatRole.User, "ticket")
            ]));

        await Assert.ThrowsAsync<ArgumentException>(() => agent.RunAsync(
            [
                new ChatMessage(ChatRole.User, "first"),
                new ChatMessage(ChatRole.User, "second")
            ]));

        await Assert.ThrowsAsync<ArgumentException>(() => agent.RunAsync(
            new ChatMessage(
                ChatRole.User,
                new AIContent[] { new DataContent(new byte[] { 0x89, 0x50 }, "image/png") })));
    }

    [Fact]
    public async Task IndependentRequestsDoNotRetainTicketText()
    {
        var fixture = new FixtureClient();
        var agent = new SupportRoutingAgent(fixture);

        await agent.RunAsync("first ticket");
        await agent.RunAsync("second ticket");

        Assert.Equal(["first ticket", "second ticket"], fixture.Inputs);
    }

    [Fact]
    public async Task ProviderFailureIsNotManualReview()
    {
        var fixture = new FixtureClient
        {
            Failure = new DecisionException("Synthetic model failure")
        };

        await Assert.ThrowsAsync<DecisionException>(() =>
            new SupportRoutingAgent(fixture).RunAsync("ticket"));
    }

    [Fact]
    public async Task PropagatesCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new SupportRoutingAgent(new FixtureClient()).RunAsync("ticket", cancellationToken: cts.Token));
    }
}

internal sealed class FixtureClient(string route = "billing") : IDecisionClient
{
    public int Calls { get; private set; }
    public List<string> Inputs { get; } = [];
    public Exception? Failure { get; init; }
    public bool IncludeMetadata { get; init; } = true;
    public bool Unanswered { get; init; }

    public Task<DecisionResponse> GetDecisionAsync(
        DecisionRequest request,
        DecisionOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Calls++;
        Inputs.Add(request.State!.Value.GetString()!);

        if (Failure is not null)
        {
            return Task.FromException<DecisionResponse>(Failure);
        }

        var question = Assert.IsType<ChoiceDecisionQuestion>(Assert.Single(request.Questions));
        DecisionAnswer answer = Unanswered
            ? new UnansweredDecisionAnswer(question.Id, question.Kind)
            : new ChoiceDecisionAnswer(question.Id, route,
                [.. question.Candidates.Select(c => new DecisionProbability(c.Id, c.Id == route ? .7 : .1))])
            {
                AdditionalProperties = IncludeMetadata ? new() { ["confidence"] = .61 } : null
            };
        return Task.FromResult(new DecisionResponse([answer])
        {
            Usage = IncludeMetadata ? new UsageDetails
            {
                InputTokenCount = 12, OutputTokenCount = 0, ReasoningTokenCount = 3, CachedInputTokenCount = 2
            } : null
        });
    }

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}
