/*
 * Purpose: Make typed text decisions with a model served by Llama App.
 * 1. Connect to the local Llama App decision endpoint and select an installed model.
 * 2. Send one synthetic support request to choice, score, and assessment operations.
 * 3. Display probabilities instead of asking a chat model to explain its answer.
 */
using ElBruno.AI.Decisions;
using ElBruno.AI.Decisions.Llama;
using Microsoft.Extensions.AI;

const string defaultModelId = "LiquidAI/d1-omni-600M-GGUF:Q8_0";

if (args.Length > 1)
{
    throw new ArgumentException("Usage: Decision-14-LlamaText [model-id]");
}

string modelId = args.Length == 1 ? args[0] : defaultModelId;
if (string.IsNullOrWhiteSpace(modelId))
{
    throw new ArgumentException("The model ID must not be empty.", nameof(args));
}

// 1. Llama App serves locally installed decision models on its default endpoint.
using var provider = new LlamaDecisionClient(new LlamaDecisionOptions
{
    Model = modelId,
    Timeout = TimeSpan.FromMinutes(3)
});
using var client = provider.AsIDecisionClient(new DecisionClientMetadata("llama", null, modelId));
using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));

await MaintenanceRequest.RunAsync(client, timeout.Token);
