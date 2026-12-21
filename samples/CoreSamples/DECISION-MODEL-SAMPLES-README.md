# Decision model samples

These samples use the experimental `Microsoft.Extensions.AI.IDecisionClient` API in Microsoft.Extensions.AI 11.1.0 (`MEAI001`). Define the questions with `DecisionDefinition<T>`, call `GetDecisionAsync`, and use `GetChoiceDistribution` for probabilities. The result is a typed decision, not generated reasoning text.

| Sample | Provider | Demonstrates |
|---|---|---|
| [Hosted routing agent](./DecisionAgent-01-FoundryHosted/README.md) | Foundry System One | Microsoft-Decision-1.1 routes a ticket to one of four teams |
| [13. Foundry Local](./Decision-13-FoundryLocal/README.md) | Foundry Local | Cached local decision model, choice, score, and assessment |
| [14. Llama App text](./Decision-14-LlamaText/README.md) | Llama App | Text-based choice, score, and assessment |
| [15. Llama App image](./Decision-15-LlamaImage/README.md) | Llama App | Image input with a typed visual choice and probability distribution |

The interface is official; the [ElBruno.AI.Decisions providers](https://github.com/elbruno/ElBruno.AI.Decisions?wt.mc_id=dotnet-0000-brunocapuano) are community maintained. Version 0.12.0 provides `AsIDecisionClient()` for text. The image sample supplies a small image-only adapter because the packaged adapter accepts text only.

Choose the provider by protocol. Microsoft-Decision-1.1 uses Foundry System One, not OpenAI Decisions. For OpenAI Decisions models such as `gpt-6-luna`, use the official `Microsoft.Extensions.AI.OpenAI` provider instead.

For local inference, cache `kev-0.8b` with the Foundry Local CLI or run Llama App with `LiquidAI/d1-omni-600M-GGUF:Q8_0` installed. The hosted sample instead requires an existing Foundry deployment.

Model probabilities and confidence are estimates, not guarantees of correctness. Evaluate decisions against representative data and retain human review for uncertain or consequential outcomes.
