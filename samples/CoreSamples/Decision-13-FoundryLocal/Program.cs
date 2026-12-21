/*
 * Purpose: Run typed decisions against a cached Foundry Local decision model.
 * 1. Connect the SDK to the model cache used by the Foundry Local CLI.
 * 2. Resolve a model that supports native choice, score, and assessment decisions.
 * 3. Print the typed results and release the model without deleting its cache.
 */
using ElBruno.AI.Decisions;
using ElBruno.AI.Decisions.Foundry.Local;
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging.Abstractions;

const string defaultModelId = "kev-0.8b";

if (args.Length > 1)
{
    throw new ArgumentException("Usage: Decision-13-FoundryLocal [model-id]");
}

string modelId = args.Length == 1 ? args[0] : defaultModelId;
if (string.IsNullOrWhiteSpace(modelId))
{
    throw new ArgumentException("The model ID must not be empty.", nameof(args));
}

// 1. Reuse the Foundry Local CLI cache. This does not download a missing model.
await FoundryLocalManager.CreateAsync(
    new Configuration { AppName = "foundry" },
    NullLogger.Instance);
FoundryLocalManager manager = FoundryLocalManager.Instance;
IModel? model = null;

try
{
    // 2. Resolve a cached model whose metadata advertises typed decision support.
    model = await FoundryLocalDecisionModelResolver.ResolveAsync(modelId);
    var provider = new FoundryLocalDecisionClient(model);
    using var client = provider.AsIDecisionClient(new DecisionClientMetadata("foundry-local", null, modelId));
    using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));

    // 3. Make three different decisions from the same synthetic support request.
    await MaintenanceRequest.RunAsync(client, timeout.Token);
}
finally
{
    try
    {
        if (model is not null)
        {
            await model.UnloadAsync();
        }
    }
    finally
    {
        manager.Dispose();
    }
}
