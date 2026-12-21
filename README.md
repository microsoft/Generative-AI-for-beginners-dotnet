# Generative AI for Beginners .NET - A Course

## Practical lessons teaching you how to build Generative AI applications in .NET

[![GitHub license](https://img.shields.io/github/license/microsoft/Generative-AI-For-beginners-dotnet.svg)](https://github.com/microsoft/Generative-AI-for-beginners-dotnet/blob/main/LICENSE)
[![GitHub contributors](https://img.shields.io/github/contributors/microsoft/Generative-AI-For-Beginners-Dotnet.svg)](https://github.com/microsoft/Generative-AI-For-Beginners-Dotnet/graphs/contributors/)
[![GitHub issues](https://img.shields.io/github/issues/microsoft/Generative-AI-For-Beginners-Dotnet.svg)](https://github.com/microsoft/Generative-AI-For-Beginners-Dotnet/issues/)
[![GitHub pull-requests](https://img.shields.io/github/issues-pr/microsoft/Generative-AI-For-Beginners-Dotnet.svg)](https://github.com/microsoft/Generative-AI-For-Beginners-Dotnet/pulls/)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg?style=flat-square)](http://makeapullrequest.com)

[![GitHub watchers](https://img.shields.io/github/watchers/microsoft/Generative-AI-For-Beginners-Dotnet.svg?style=social&label=Watch)](https://github.com/microsoft/Generative-AI-For-Beginners-Dotnet/watchers/)
[![GitHub forks](https://img.shields.io/github/forks/microsoft/Generative-AI-For-Beginners-Dotnet.svg?style=social&label=Fork)](https://github.com/microsoft/Generative-AI-For-Beginners-Dotnet/network/)
[![GitHub stars](https://img.shields.io/github/stars/microsoft/Generative-AI-For-Beginners-Dotnet.svg?style=social&label=Star)](https://github.com/microsoft/Generative-AI-For-Beginners-Dotnet/stargazers/)

[![Azure AI Community Discord](https://img.shields.io/discord/1113626258182504448?label=Azure%20AI%20Community%20Discord)](https://aka.ms/ai-discord/dotnet)

[![Microsoft Foundry GitHub Discussions](https://img.shields.io/badge/Discussions-Microsoft%20Foundry-blueviolet?logo=github&style=for-the-badge)](https://aka.ms/ai-discussions/dotnet)

![Generative AI for Beginners .NET logo](./images/main-logo.jpg)

Welcome to **Generative AI for Beginners .NET**, the hands-on course for .NET developers diving into the world of Generative AI!

This isn’t your typical “here’s some theory, good luck” course. This repository is all about **real-world applications** and **live coding** to empower .NET developers to take full advantage of Generative AI.

This is **hands-on**, **practical**, and designed to be **fun**!

Don't forget to [star (🌟) this repo](https://docs.github.com/en/get-started/exploring-projects-on-github/saving-repositories-with-stars) to find it easier later.

➡️Get your own copy by [Forking this repo](https://github.com/microsoft/Generative-AI-for-beginners-dotnet/fork) and find it next in your own repositories.

## ✨ What's New

We're constantly improving this course with the latest AI tools, models, and practical samples:

- **🎯 Decision samples use the official MEAI abstraction (December 2026)**

  Explore the experimental `Microsoft.Extensions.AI.IDecisionClient` API across hosted support routing and local text and image decisions. Community providers connect the samples to Microsoft-Decision-1.1, Foundry Local, and Llama App.

  👉 [Explore all decision model samples](./samples/CoreSamples/DECISION-MODEL-SAMPLES-README.md)

- **🎯 Local decision models: three new samples (November 2026)**

  Explore typed decisions with Foundry Local and Llama App, including text classification, scoring, assessments, and image-based choices.

  👉 [Explore the local decision model samples](./samples/CoreSamples/DECISION-MODEL-SAMPLES-README.md)

- **🧭 Milvus vector search with Microsoft.Extensions.VectorData (November 2026)**

  Compare another vector database provider with the same movie-search sample and `Microsoft.Extensions.VectorData` API. The sample uses a local Milvus 2.6 Docker container, Azure OpenAI embeddings, and a Docker-backed integration test that needs no Azure credentials.

  👉 [Explore the Milvus vector search sample](./samples/CoreSamples/RAGSimple-06MEAIVectorsMilvus/)

- **🎯 Decision-powered Hosted Agent: new sample (November 2026)**

  Route synthetic support tickets with a custom **Microsoft Agent Framework** `AIAgent` and **Microsoft-Decision-1.1** through Foundry System One. The sample returns a typed decision through Foundry's Responses protocol, without adding a chat model, and includes offline tests plus a C# caller for a deployed Hosted Agent.

  👉 [Explore the decision-powered Hosted Agent sample](./samples/CoreSamples/DecisionAgent-01-FoundryHosted/)

- **🤖 GitHub Copilot SDK with BYOK — new sample (October 2026)**

  Use the **GitHub Copilot SDK** from .NET with your own model deployment hosted in **Microsoft Foundry** or **Azure OpenAI**. The sample shows the minimal BYOK (Bring Your Own Key) setup: routing inference through a `ProviderConfig`, authenticating with `AzureCliCredential` or an API key, and sending a single model request with tools and skills disabled.

  👉 [Explore the Copilot SDK BYOK sample](./samples/CoreSamples/GitHubCopilotSDK-01-BYOK/)

- **🖥️ Foundry Local alternative learning path**

  Follow all five lessons with **Microsoft Foundry Local**: native Hello World, MEAI techniques, local embeddings/RAG, Agent Framework and local MCP. No Azure credentials or Ollama are required. Initial downloads need internet; vision/audio and platform-specific reference demos remain optional.

  👉 [Follow the Foundry Local learning path](./docs/foundry-local-learning-path.md)

- **🚀 Microsoft Agent Framework v1.0 GA (April 2026)**

  All 28 MAF samples upgraded from preview to **stable v1.0** packages. This includes a **breaking change:** `Microsoft.Agents.AI.AzureAI` renamed to `Microsoft.Agents.AI.Foundry`.

  **2 new Hosted Agent scenarios** — deploy containerized agents to Azure Foundry Agent Service:
  - [MAF-HostedAgent-01-TimeZone](samples/MAF/MAF-HostedAgent-01-TimeZone/) — Basic hosted agent with timezone tool
  - [MAF-HostedAgent-02-MultiAgent](samples/MAF/MAF-HostedAgent-02-MultiAgent/) — Multi-agent Research Assistant workflow

  Multi-agent workflows, streaming, persistence, and MCP all production-ready.
  
  👉 [Official GA Release](https://github.com/microsoft/agent-framework/releases/tag/dotnet-1.0.0) | [Foundry Agent Service GA](https://devblogs.microsoft.com/foundry/foundry-agent-service-ga/)

- **🚀 Microsoft Agent Framework Reaches Release Candidate!**

  [Microsoft Agent Framework](https://devblogs.microsoft.com/foundry/microsoft-agent-framework-reaches-release-candidate/) has reached **Release Candidate** (`1.0.0-rc1`) — a framework for building agents and multi-agent systems in .NET. Our samples are being migrated to the RC APIs. In the meantime, explore 25+ Agent Framework samples covering console apps, web chat, multi-agent workflows, and Foundry integration.

  👉 [Explore the Agent Framework Samples](./samples/MAF/)

- **🧪 Optional provider-specific samples**

  Additional provider-specific samples remain available in the repo, including Claude-via-Foundry integrations and legacy video-generation experiments. They are useful reference material, but they are **not** part of the current recommended beginner-to-advanced learning path.
  
  👉 [Browse the MAF samples](./samples/MAF/) and [CoreSamples](./samples/CoreSamples/)

[View all previous updates in our What's New archive](./10-WhatsNew/readme.md)

## 🚀 Introduction

Generative AI is transforming software development, and .NET is no exception. This course aims to simplify the journey by offering:

- Short videos for core concepts, alongside current written walkthroughs.
- Fully functional .NET code samples you can run and explore.
- Integration with tools, including **GitHub Codespaces** for seamless setup and fast time-to-code. Choose **Azure OpenAI Services** / **Microsoft Foundry**, or local inference with **Ollama** or **Foundry Local**.

You'll learn how to implement Generative AI into .NET projects, from basic text generation to building full-fledged solutions using cloud or local providers.

## 📦 Each Lesson Includes

- **Videos where available**: Recorded overviews complement the written lessons. Unavailable video shortcuts are marked rather than presented as working recordings.
- **Complete Code Samples**: Fully functional and ready to run.
- **Step-by-Step Guidance**: Simple instructions to help you learn and implement the concepts.
- **Deep Dive References**: This course focuses on the practical implementation of GenAI, to get deeper into the theoretical we also provide links to explanations in [Generative AI for Beginners - A Course](https://github.com/microsoft/generative-ai-for-beginners) when needed.

## 🗃️ Lessons

| #   | **Lesson Link** | **Description** |
| --- | --- | --- |
| 01  | [**Introduction to Generative AI**](./01-IntroductionToGenerativeAI/readme.md) | <ul><li>What generative AI is and how it differs from traditional programming</li><li>Why .NET is a first-class citizen for AI development</li><li>The Microsoft AI stack and where each piece fits</li><li>How to run samples in GitHub Codespaces or configure local development</li></ul> |
| 02  | [**Generative AI Techniques**](./02-GenerativeAITechniques/readme.md) | <ul><li>How to create chat conversations with context and memory</li><li>How text embeddings work and why they matter</li><li>How to process different content types including images and documents</li><li>How to call AI models using Microsoft.Extensions.AI abstractions</li></ul> |
| 03  | [**AI Patterns and Applications**](./03-AIPatternsAndApplications/readme.md) | <ul><li>How to build semantic search that understands meaning</li><li>How to implement retrieval augmented generation (RAG)</li><li>How to create applications that process and understand documents</li><li>When to use each pattern and how to combine them</li></ul> |
| 04  | [**AI Agents with Microsoft Agent Framework**](./04-AgentsWithMAF/readme.md) | <ul><li>What makes an agent different from a chatbot</li><li>How to build agents that use tools and take actions</li><li>How to orchestrate multiple agents working together</li><li>How to integrate with Model Context Protocol (MCP)</li></ul> |
| 05  | [**Responsible AI**](./05-ResponsibleAI/readme.md) | <ul><li>How to identify and mitigate bias in AI applications</li><li>How to implement content safety and guardrails</li><li>How to build transparency and explainability into your systems</li><li>Ethical considerations specific to agentic systems</li></ul> |

## 🌐 Multi-Language Support

| Language             | Code | Link to Translated README                               | Last Updated |
|----------------------|------|---------------------------------------------------------|--------------|
| Chinese (Simplified) | zh   | [Chinese Translation](./translations/zh/README.md)      | 2025-06-24   |
| Chinese (Traditional)| tw   | [Chinese Translation](./translations/tw/README.md)      | 2025-06-24   |
| French               | fr   | [French Translation](./translations/fr/README.md)       | 2025-06-24   |
| Japanese             | ja   | [Japanese Translation](./translations/ja/README.md)     | 2025-06-24   |
| Korean               | ko   | [Korean Translation](./translations/ko/README.md)       | 2025-06-24   |
| Portuguese           | pt   | [Portuguese Translation](./translations/pt/README.md)   | 2025-06-24   |
| Spanish              | es   | [Spanish Translation](./translations/es/README.md)      | 2025-06-24   |
| German               | de   | [German Translation](./translations/de/README.md)       | 2025-06-24   |

> **Note:** All translations were updated to match the original content on **2025-06-24**. See [PR #161](https://github.com/microsoft/Generative-AI-for-beginners-dotnet/pull/161) for details.

## 🛠️ What You Need

To get started, you'll need:

1. The **.NET 11 SDK (11.0.100 or later)** and a basic understanding of .NET.
2. A local clone of this repository. A GitHub account is needed only for forking, contributing, or using Codespaces.
3. **One AI provider**: [Ollama](./01-IntroductionToGenerativeAI/setup-local-ollama.md), [Foundry Local](./01-IntroductionToGenerativeAI/setup-foundry-local.md), or [Azure OpenAI / Microsoft Foundry](./01-IntroductionToGenerativeAI/setup-azure-openai.md).

**Ollama learners do not need an Azure account, Azure CLI, API keys, or Codespaces.** The core local route covers chat, history, streaming, structured output, tools, caching, semantic search, RAG, and agents.

Most samples target .NET 11, including the file-based `app.cs` samples. The root
`global.json` selects a stable .NET 11 SDK; the new local decision and Foundry Local
learning samples target .NET 10 and also require its runtime. Windows-specific samples
retain their Windows requirements. Existing user secrets IDs and configuration keys are unchanged.

For the Azure route, you also need an Azure account and the tools described in the Azure setup guide. Azure Developer CLI (`azd`) is needed for automated resource provisioning. Cloud-specific services are optional branches, not local prerequisites.

## Quick Start with Foundry Local

With the .NET 11 SDK and .NET 10 runtime installed, run from the repository root:

```powershell
dotnet run --project .\samples\CoreSamples\FoundryLocal-00NativeChat -- --prepare
```

`--prepare` permits the first model download; subsequent runs reuse the cache. No separately installed CLI/service or Azure key is needed. See [setup and hardware requirements](./01-IntroductionToGenerativeAI/setup-foundry-local.md) and the [Foundry Local learning path](./docs/foundry-local-learning-path.md) for all five lessons.

## Quick Start with Ollama

Install and start [Ollama](https://ollama.com/download), then run these commands from the repository root:

```powershell
ollama pull phi4-mini
dotnet run .\samples\CoreSamples\BasicChat-03Ollama\app.cs
```

Expect a sentiment analysis of four product reviews. First run restores NuGet packages; models and packages must be downloaded before offline use.

Continue with the [local setup and troubleshooting guide](./01-IntroductionToGenerativeAI/setup-local-ollama.md), then follow the [Ollama-only learning path](./docs/ollama-learning-path.md) through all five lessons. That path lists exact commands, models, expected results, and optional network dependencies.

---

## 🚀 Quick Start with Azure

### Automated Setup (Recommended)

For first-time Azure users, we provide an automated setup script that deploys all necessary resources:

```powershell
# Navigate to the repository root
cd Generative-AI-for-beginners-dotnet

# Run the setup script
./setup.ps1
```

This will:

- ✅ Deploy Azure OpenAI resources (gpt-5-mini, text-embedding-3-small)
- ✅ Create necessary storage and support services
- ✅ Configure .NET User Secrets automatically
- ✅ Display your Azure OpenAI endpoint and credentials

**For detailed instructions, see [Azure Resource Setup Guide](./01-IntroductionToGenerativeAI/setup-azure-openai.md?WT.mc_id=academic-105485-koreyst).**

---

## Manual Setup for Existing Azure Accounts

If you already have an Azure OpenAI account and the models deployed, configure secrets directly:

```powershell
# Set shared secrets (used by all samples)
dotnet user-secrets set --id genai-beginners-dotnet "AzureOpenAI:Endpoint" "https://<your-region>.openai.azure.com/"
dotnet user-secrets set --id genai-beginners-dotnet "AzureOpenAI:Deployment" "gpt-5-mini"
dotnet user-secrets set --id genai-beginners-dotnet "AzureOpenAI:EmbeddingDeployment" "text-embedding-3-small"
```

Then navigate to any sample and run:

```powershell
cd samples/CoreSamples/BasicChat-01MEAI
dotnet run app.cs
```

> **Note:** Azure OpenAI samples use `az login` for authentication. Run `az login` before running any Azure sample.

**For detailed manual setup options, see [Azure Resource Setup Guide](./01-IntroductionToGenerativeAI/setup-azure-openai.md?WT.mc_id=academic-105485-koreyst).**

---

## 🧹 Resource Cleanup

When you're done with the course, clean up Azure resources to avoid ongoing charges:

```powershell
./cleanup.ps1
```

This will:

- Delete all Azure resources
- Clear local configuration
- Remove User Secrets

**Learn more in [Azure Resource Setup Guide - Cleanup](./01-IntroductionToGenerativeAI/setup-azure-openai.md?WT.mc_id=academic-105485-koreyst#resource-cleanup).**

## Dependency maintenance and validation

Samples pin NuGet versions for reproducible builds. The dependency refresh targets current stable releases; preview-only integrations and samples that already require newer preview APIs retain explicit preview versions. Keeping packages current reduces exposure to known dependency issues, but is not a security guarantee.

To check direct and transitive dependencies for a solution without calling an AI service:

```powershell
dotnet restore .\samples\CoreSamples\CoreGenerativeAITechniques.sln -p:EnableWindowsTargeting=true -p:NuGetAuditMode=all -warnaserror:NU1901,NU1902,NU1903,NU1904
dotnet list .\samples\CoreSamples\CoreGenerativeAITechniques.sln package --vulnerable --include-transitive
```

Repeat for each affected solution. Build CI treats known NuGet vulnerability advisories as errors, and Dependabot monitors the current `samples` directories. For local inference and documentation checks, follow the [Ollama validation instructions](./docs/ollama-learning-path.md#validate-your-environment). Cloud services, microphones, cameras, and other model runtimes require their own configured environments; a successful build does not verify those runtime integrations.

## 🤝 Want to Help?

Contributions are welcome! Here's how you can help:

- [Report issues](https://github.com/microsoft/Generative-AI-for-beginners-dotnet/issues/new) or bugs in the repo.

- Improve existing code samples or add new ones, fork this repo and propose some changes!
- Suggest additional lessons or enhancements.
- Do you have suggestions or found spelling or code errors?, [create a pull request](https://github.com/microsoft/Generative-AI-for-beginners-dotnet/compare)

Check the [CONTRIBUTING.MD](./CONTRIBUTING.MD) file for details on how to get involved.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](./LICENSE) file for details.

## 🌐 Other Courses

We have a lot of other content to help your learning journey. Check out:

### Generative AI Series

[![Generative AI for Beginners](https://img.shields.io/badge/Generative%20AI%20for%20Beginners-8B5CF6?style=for-the-badge&labelColor=E5E7EB&color=8B5CF6)](https://github.com/microsoft/generative-ai-for-beginners?WT.mc_id=academic-105485-koreyst)
[![Generative AI (.NET)](https://img.shields.io/badge/Generative%20AI%20(.NET)-9333EA?style=for-the-badge&labelColor=E5E7EB&color=9333EA)](https://github.com/microsoft/Generative-AI-for-beginners-dotnet?WT.mc_id=academic-105485-koreyst)
[![Generative AI (Java)](https://img.shields.io/badge/Generative%20AI%20(Java)-C084FC?style=for-the-badge&labelColor=E5E7EB&color=C084FC)](https://github.com/microsoft/generative-ai-for-beginners-java?WT.mc_id=academic-105485-koreyst)
[![Generative AI (JavaScript)](https://img.shields.io/badge/Generative%20AI%20(JavaScript)-E879F9?style=for-the-badge&labelColor=E5E7EB&color=E879F9)](https://github.com/microsoft/generative-ai-with-javascript?WT.mc_id=academic-105485-koreyst)

---

### Core Learning

[![ML for Beginners](https://img.shields.io/badge/ML%20for%20Beginners-22C55E?style=for-the-badge&labelColor=E5E7EB&color=22C55E)](https://aka.ms/ml-beginners?WT.mc_id=academic-105485-koreyst)
[![Data Science for Beginners](https://img.shields.io/badge/Data%20Science%20for%20Beginners-84CC16?style=for-the-badge&labelColor=E5E7EB&color=84CC16)](https://aka.ms/datascience-beginners?WT.mc_id=academic-105485-koreyst)
[![AI for Beginners](https://img.shields.io/badge/AI%20for%20Beginners-A3E635?style=for-the-badge&labelColor=E5E7EB&color=A3E635)](https://aka.ms/ai-beginners?WT.mc_id=academic-105485-koreyst)
[![Cybersecurity for Beginners](https://img.shields.io/badge/Cybersecurity%20for%20Beginners-F97316?style=for-the-badge&labelColor=E5E7EB&color=F97316)](https://github.com/microsoft/Security-101?WT.mc_id=academic-96948-sayoung)
[![Web Dev for Beginners](https://img.shields.io/badge/Web%20Dev%20for%20Beginners-EC4899?style=for-the-badge&labelColor=E5E7EB&color=EC4899)](https://aka.ms/webdev-beginners?WT.mc_id=academic-105485-koreyst)
[![IoT for Beginners](https://img.shields.io/badge/IoT%20for%20Beginners-14B8A6?style=for-the-badge&labelColor=E5E7EB&color=14B8A6)](https://aka.ms/iot-beginners?WT.mc_id=academic-105485-koreyst)
[![XR Development for Beginners](https://img.shields.io/badge/XR%20Development%20for%20Beginners-38BDF8?style=for-the-badge&labelColor=E5E7EB&color=38BDF8)](https://github.com/microsoft/xr-development-for-beginners?WT.mc_id=academic-105485-koreyst)

## Getting Help

If you get stuck or have any questions about building AI apps, join:

[![Microsoft Foundry Discord](https://img.shields.io/badge/Discord-Microsoft_Foundry_Community_Discord-blue?style=for-the-badge&logo=discord&color=5865f2&logoColor=fff)](https://aka.ms/foundry/discord)

If you have product feedback or errors while building visit:

[![Microsoft Foundry Developer Forum](https://img.shields.io/badge/GitHub-Microsoft_Foundry_Developer_Forum-blue?style=for-the-badge&logo=github&color=000000&logoColor=fff)](https://aka.ms/foundry/forum)
