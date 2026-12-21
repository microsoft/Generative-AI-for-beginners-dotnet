/*
 * Purpose: Adapt one native decision call to the Microsoft Agent Framework contract.
 * 1. Accept exactly one bounded text ticket from the caller.
 * 2. Ask the native decision model to choose one of four routes.
 * 3. Return a typed result without generating a chat explanation.
 */
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace SupportRouting;

public sealed class SupportRoutingAgent(IDecisionClient decisions) : AIAgent
{
    public const int MaximumTicketBytes = 64 * 1024;
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static readonly DecisionDefinition<TeamDecision> Definition =
        DecisionDefinition<TeamDecision>.Create(b => b.Choice(r => r.Team));

    public override string Name => "support-routing";
    public override string Description => "Suggests a support team using a native bounded decision.";

    protected override async Task<AgentResponse> RunCoreAsync(
        IEnumerable<ChatMessage> messages,
        AgentSession? session = null,
        AgentRunOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var ticket = ReadTicket(messages);
        var result = await decisions.GetDecisionAsync(ticket, Definition, cancellationToken: cancellationToken);
        var team = result.Result.Team;
        var choice = (ChoiceDecisionAnswer)result.Answers.Single();
        double? confidence = choice.AdditionalProperties?.TryGetValue("confidence", out var value) == true
            ? value as double?
            : null;

        var usage = result.Usage is null
            ? null
            : new RoutingUsage(
                result.Usage.InputTokenCount,
                result.Usage.OutputTokenCount,
                result.Usage.TotalTokenCount,
                result.Usage.ReasoningTokenCount,
                result.Usage.CachedInputTokenCount);

        var decision = new RoutingDecision(
            team,
            confidence,
            result.GetChoiceDistribution(r => r.Team),
            usage,
            $"Suggested team: {choice.SelectedCandidateId}. A person should confirm the route before taking action.");

        return new AgentResponse(new ChatMessage(
            ChatRole.Assistant,
            JsonSerializer.Serialize(decision, JsonOptions)));
    }

    protected override async IAsyncEnumerable<AgentResponseUpdate> RunCoreStreamingAsync(
        IEnumerable<ChatMessage> messages,
        AgentSession? session = null,
        AgentRunOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = await RunCoreAsync(messages, session, options, cancellationToken);
        yield return new AgentResponseUpdate
        {
            Role = ChatRole.Assistant,
            Contents = [new TextContent(response.Messages.Single().Text)]
        };
    }

    private static string ReadTicket(IEnumerable<ChatMessage> messages)
    {
        var input = messages.ToArray();
        if (input.Length != 1 ||
            input[0].Role != ChatRole.User ||
            input[0].Contents.Count != 1 ||
            input[0].Contents[0] is not TextContent text ||
            string.IsNullOrWhiteSpace(text.Text))
        {
            throw new ArgumentException("Supply exactly one non-empty text ticket as user input.");
        }

        if (Encoding.UTF8.GetByteCount(text.Text) > MaximumTicketBytes)
        {
            throw new ArgumentException($"The ticket must not exceed {MaximumTicketBytes / 1024} KiB of UTF-8 text.");
        }

        return text.Text;
    }

    protected override ValueTask<AgentSession> CreateSessionCoreAsync(
        CancellationToken cancellationToken = default) => new(new RoutingSession());

    protected override ValueTask<JsonElement> SerializeSessionCoreAsync(
        AgentSession session,
        JsonSerializerOptions? jsonSerializerOptions = null,
        CancellationToken cancellationToken = default) =>
        new(JsonSerializer.SerializeToElement(new { }, jsonSerializerOptions));

    protected override ValueTask<AgentSession> DeserializeSessionCoreAsync(
        JsonElement serializedState,
        JsonSerializerOptions? jsonSerializerOptions = null,
        CancellationToken cancellationToken = default) => new(new RoutingSession());

    private sealed class RoutingSession : AgentSession;
}
