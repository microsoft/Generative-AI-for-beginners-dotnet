using System.Text.Json;
using ElBruno.AI.Decisions.Llama;
using Microsoft.Extensions.AI;

// The 0.12.0 text adapter rejects DataContent. This provider handles one image and one choice.
internal sealed class LlamaImageDecisionClient(string modelId) : IDecisionClient
{
    private readonly LlamaDecisionClient _provider = new(new LlamaDecisionOptions
    {
        Model = modelId,
        Timeout = TimeSpan.FromMinutes(3)
    });

    public async Task<DecisionResponse> GetDecisionAsync(
        DecisionRequest request, DecisionOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (options is not null ||
            request.State is not { ValueKind: JsonValueKind.String } state ||
            request.Contents is not [DataContent image] ||
            request.Questions is not [ChoiceDecisionQuestion question])
        {
            throw new NotSupportedException("Expected text state, one image and one choice question without options.");
        }

        var candidates = question.Candidates.ToDictionary(c => c.Id, c => (string?)ReadText(c.Description));
        var nativeRequest = new LlamaDecisionRequest(state.GetString()!, new Dictionary<string, LlamaQuestion>
        {
            [question.Id] = new LlamaChoiceQuestion(ReadText(question.Instructions), candidates)
        })
        {
            Images = [new(image.MediaType, image.Data.ToArray())]
        };

        var response = await _provider.DecideAsync(nativeRequest, cancellationToken);
        if (!response.Answers.TryGetValue(question.Id, out var answer) || answer is not LlamaChoiceAnswer choice)
        {
            throw new InvalidDataException("The model response did not contain the expected condition choice.");
        }

        return new DecisionResponse([new ChoiceDecisionAnswer(question.Id, choice.Choice,
            [.. choice.Probabilities.Select(p => new DecisionProbability(p.Key, p.Value))])])
        {
            ModelId = response.Model ?? modelId
        };
    }

    private static string ReadText(IList<AIContent> content) => content is [TextContent text]
        ? text.Text
        : throw new NotSupportedException("Expected a single text instruction or description.");

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() => _provider.Dispose();
}
