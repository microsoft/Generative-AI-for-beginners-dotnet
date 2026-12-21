using System.ComponentModel;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

internal enum MaintenanceTeam
{
    [JsonStringEnumMemberName("plumbing"), Description("Water leaks and drains")]
    Plumbing,
    [JsonStringEnumMemberName("electrical"), Description("Lights and wiring")]
    Electrical,
    [JsonStringEnumMemberName("other"), Description("Other problems or unclear requests")]
    Other
}

internal sealed record MaintenanceRequest(MaintenanceTeam Route, double Urgency, double ContactRequested)
{
    public static async Task RunAsync(IDecisionClient client, CancellationToken cancellationToken)
    {
        const string request = "The kitchen tap is leaking. Please contact me.";
        var definition = DecisionDefinition<MaintenanceRequest>.Create(b =>
        {
            b.Choice(r => r.Route, "Which team should handle this request?");
            b.ExpectedScore(r => r.Urgency,
                [new("Routine", "Routine"), new("Soon", "Soon"), new("Immediate", "Immediate")],
                "How urgent is this request?");
            b.BinaryProbability(r => r.ContactRequested, "The customer asks to be contacted.");
        });

        var response = await client.GetDecisionAsync(request, definition, cancellationToken: cancellationToken);
        var result = response.Result;
        var choice = response.Answers.OfType<ChoiceDecisionAnswer>().Single();
        var score = response.Answers.OfType<ScoreDecisionAnswer>().Single();
        Console.WriteLine($"Model: {response.ModelId}");
        Console.Write($"Route: {result.Route.ToString().ToLowerInvariant()}");
        if (choice.AdditionalProperties?.TryGetValue("confidence", out var confidence) == true)
        {
            Console.Write($" (confidence: {confidence:P1})");
        }
        Console.WriteLine();
        foreach (var (team, probability) in response.GetChoiceDistribution(r => r.Route))
        {
            Console.WriteLine($"  {team.ToString().ToLowerInvariant()}: {probability:P1}");
        }

        Console.WriteLine($"Urgency score (expected rubric position): {result.Urgency:F2}");
        foreach (var level in score.Probabilities)
        {
            Console.WriteLine($"  {level.Id}: {level.Value:P1}");
        }

        Console.WriteLine($"Contact requested probability: {result.ContactRequested:P1}");
        Console.WriteLine("Probabilities and confidence are model estimates, not guarantees of correctness.");
    }
}
