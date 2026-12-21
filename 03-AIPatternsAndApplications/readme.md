# Lesson 3: AI Patterns and Applications in .NET

In this lesson you'll learn how to apply AI patterns to solve real problems. This is where concepts become solutions. You'll build applications that understand meaning, ground responses in your data, and process documents intelligently.

---

![AI Patterns and Applications](./images/LIM_GAN_07_thumb_w480.png)

The previous video shortcut redirects to search, not a recording. Use the written walkthroughs below and the [local learning path](../docs/ollama-learning-path.md).

---

## What You'll Learn

**Ollama route:** Continue with [fully local embeddings, semantic search, and RAG](../samples/CoreSamples/Ollama-02RAG/README.md). The [local learning path](../docs/ollama-learning-path.md) also identifies optional vision models and cloud-only branches. A local vector database does not imply the embedding model is local.

**Foundry Local alternative:** [Local embeddings and RAG](../samples/CoreSamples/FoundryLocal-02RAG/README.md) use Foundry models for both vectors and answers. The [Foundry Local route](../docs/foundry-local-learning-path.md) explains dimension checks and optional vision/audio.

- How embeddings represent meaning as numbers
- Build semantic search that understands intent, not just keywords
- Implement Retrieval-Augmented Generation (RAG) to ground AI in your data
- Create applications that process and understand documents and images
- Know when to use each pattern and how to combine them

---

## Lesson Structure

This lesson is divided into five parts:

### [Part 1: Embeddings and Semantic Search](./01-embeddings-semantic-search.md)

Understand how AI represents meaning as vectors and build search that finds by intent.

### [Part 2: Retrieval-Augmented Generation (RAG)](./02-retrieval-augmented-generation.md)

Ground AI responses in your own documents and data.

### [Part 3: Vision and Document Understanding](./03-vision-document-understanding.md)

Process images, PDFs, and visual content with multimodal AI.

### [Part 4: Combining Patterns](./04-combining-patterns.md)

Build sophisticated applications that combine multiple patterns.

### [Part 5: Local Model Runners](./05-LocalModelRunners.md)

Run AI models locally using AI Toolkit, Docker Model Runner, and Foundry Local.

---

## Why Patterns Matter

In the previous lesson, you learned the techniques: chat, streaming, function calling, middleware. But techniques alone don't solve problems.

**Patterns** are proven combinations of techniques that solve specific types of problems:

| Pattern | Problem It Solves |
|---------|------------------|
| **Semantic Search** | "Find things by meaning, not keywords" |
| **RAG** | "Answer questions using my specific data" |
| **Vision Processing** | "Understand and extract information from images" |
| **Document Understanding** | "Process and analyze document content" |
| **Local Model Runners** | "Run AI privately and offline on my own hardware" |

This lesson teaches you to recognize problems and apply the right pattern.

---

## Sample Code Reference

All code samples for this lesson are located in the **[`samples/CoreSamples/`](../samples/CoreSamples/)** directory:

| Category | Samples | Description |
|----------|---------|-------------|
| **Fully Local RAG** | [Ollama-02RAG](../samples/CoreSamples/Ollama-02RAG/README.md) | Ollama embeddings and chat with sqlite-vec, no Azure |
| **Embeddings & RAG** | [RAGSimple-02MEAIVectorsMemory](../samples/CoreSamples/RAGSimple-02MEAIVectorsMemory/) | Local sqlite-vec store with Azure embeddings |
| | [RAGSimple-03MEAIVectorsAISearch](../samples/CoreSamples/RAGSimple-03MEAIVectorsAISearch/) | Azure AI Search |
| | [RAGSimple-04MEAIVectorsQdrant](../samples/CoreSamples/RAGSimple-04MEAIVectorsQdrant/) | Qdrant vector store |
| | [RAGSimple-05MEAIVectorsChroma](../samples/CoreSamples/RAGSimple-05MEAIVectorsChroma/) | Chroma in Docker through the VectorData abstraction |
| | [RAGSimple-06MEAIVectorsMilvus](../samples/CoreSamples/RAGSimple-06MEAIVectorsMilvus/) | Milvus in Docker through the VectorData abstraction |
| **Vision** | [Vision-01MEAI-AzureOpenAI](../samples/CoreSamples/Vision-01MEAI-AzureOpenAI/) | Vision with Azure OpenAI |
| | [Vision-02MEAI-Ollama](../samples/CoreSamples/Vision-02MEAI-Ollama/) | Local vision with Ollama |
| | [Vision-03MEAI-AOAI](../samples/CoreSamples/Vision-03MEAI-AOAI/) | Vision with Azure OpenAI |
| **Local Models** | [AIToolkit-02-MEAI-Chat](../samples/CoreSamples/AIToolkit-02-MEAI-Chat/) | AI Toolkit with MEAI |
| | [DockerModels-02-MEAI-Chat](../samples/CoreSamples/DockerModels-02-MEAI-Chat/) | Docker Model Runner with MEAI |
| | [AIFoundryLocal-01-MEAI-Chat](../samples/CoreSamples/AIFoundryLocal-01-MEAI-Chat/) | Foundry Local with MEAI |
| **Decision Models** | [Decision model samples](../samples/CoreSamples/DECISION-MODEL-SAMPLES-README.md) | Experimental `IDecisionClient` for hosted routing and local text and image decisions |

Each lesson document links directly to the relevant samples.

---

## Let's Begin

Start with understanding how AI represents meaning:

[Continue to Part 1: Embeddings and Semantic Search →](./01-embeddings-semantic-search.md)

---

## Next Steps

Once you complete all parts of this lesson, you'll be ready for AI Agents in Lesson 4:

- Building autonomous agents that make decisions
- Multi-agent orchestration
- Agent tools and plugins

[Continue to Lesson 4: AI Agents →](../04-AgentsWithMAF/readme.md)

---

## Additional Resources

- [Microsoft.Extensions.VectorData Documentation](https://learn.microsoft.com/dotnet/ai/conceptual/vector-databases): Working with vector databases in .NET
- [Build a Vector Search App](https://learn.microsoft.com/dotnet/ai/quickstarts/quickstart-ai-chat-with-data): End-to-end quickstart for semantic search
- [Embeddings Explained](https://learn.microsoft.com/dotnet/ai/conceptual/embeddings): How AI represents meaning as numbers
