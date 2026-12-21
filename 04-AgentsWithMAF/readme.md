# Lesson 4: AI Agents with Microsoft Agent Framework

Everything you've learned (chat, function calling, RAG, vision) comes together here. **Agents** are the natural evolution of AI applications: systems that don't just respond, but reason, plan, and act.

---

## What You'll Learn

**Ollama route:** [MAF-Ollama-01](../samples/MAF/MAF-Ollama-01/README.md) covers a basic agent, a read-only tool, and a local writer/editor sequence. [MCP-04-LocalTools](../samples/CoreSamples/MCP-04-LocalTools/README.md) adds a local MCP server. Use the [local learning path](../docs/ollama-learning-path.md) to avoid mixed-provider or hosted-cloud branches.

**Foundry Local alternative:** [Actual Agent Framework agents](../samples/MAF/MAF-FoundryLocal-01/README.md) and [local stdio MCP](../samples/CoreSamples/MCP-FoundryLocal-LocalTools/README.md) use generic MEAI integration, not a dedicated .NET Foundry Local provider. Follow the [Foundry Local route](../docs/foundry-local-learning-path.md).

| Concept | What It Means |
|---------|---------------|
| **Agents vs Chatbots** | Why agents are fundamentally different from chat applications |
| **Agent Framework** | Microsoft's unified foundation for building AI agents |
| **Tools & Actions** | How agents call functions and interact with external systems |
| **Multi-Agent Workflows** | Orchestrating multiple specialized agents together |
| **Model Context Protocol (MCP)** | Extending agent capabilities with standardized tool servers |

---

## From Chatbot to Agent

Think about the difference:

| Chatbot | Agent |
|---------|-------|
| Responds to questions | Accomplishes objectives |
| Stateless conversation | Maintains context and memory |
| You provide all information | Retrieves information autonomously |
| Single interaction | Multi-step reasoning |
| Follows your instructions | Plans and executes on its own |

**A chatbot answers. An agent acts.**

---

## The Agent Architecture

An agent combines everything we've learned:

```
                    ┌─────────────────────────────────────┐
                    │           AI AGENT                  │
                    │                                     │
User Input ────────►│  ┌─────────────────────────────┐   │
                    │  │   LLM (Reasoning Engine)    │   │
                    │  │   - Understands context     │   │
                    │  │   - Plans next steps        │   │
                    │  │   - Decides which tools     │   │
                    │  └─────────────────────────────┘   │
                    │           │         │              │
                    │     ┌─────┴─────┬───┴────┐         │
                    │     ▼           ▼        ▼         │
                    │  ┌─────┐   ┌─────┐   ┌─────┐       │
                    │  │Tools│   │Memory│  │Context│     │
                    │  └─────┘   └─────┘   └─────┘       │
                    │                                     │
                    └─────────────────────────────────────┘
                                     │
                                     ▼
                              Response + Actions
```

**Learn more:** [What are agents?](https://learn.microsoft.com/dotnet/ai/conceptual/agents) on Microsoft Learn.

---

## Why Microsoft Agent Framework?

[Microsoft Agent Framework](https://github.com/microsoft/agent-framework) is an open-source development kit that:

- **Provides** a unified framework for building agents and multi-agent systems in .NET
- **Provides** enterprise-grade features (telemetry, filters, type safety)
- **Supports** multiple AI providers (Azure OpenAI, OpenAI, Ollama)
- **Enables** both single agents and complex multi-agent workflows
- **Integrates** with Model Context Protocol for extended capabilities

**Learn more:** [Agent Framework Overview](https://learn.microsoft.com/agent-framework/overview/agent-framework-overview) provides a comprehensive introduction to the framework's architecture and capabilities.

```bash
# Install the Agent Framework
dotnet add package Microsoft.Agents.AI.OpenAI --version 1.27.0
```

---

## Lesson Structure

This lesson is divided into four parts:

### [Part 1: Building Your First Agent](./01-building-first-agent.md)
Create a simple agent, understand the `AIAgent` abstraction, and see how agents differ from raw chat completions.

### [Part 2: Agents with Tools](./02-agents-with-tools.md)
Give your agent the ability to take actions (query databases, call APIs, execute code) through function tools.

### [Part 3: Multi-Agent Workflows](./03-multi-agent-workflows.md)
Orchestrate multiple specialized agents working together: sequential pipelines, handoffs, and group collaboration.

### [Part 4: Model Context Protocol (MCP)](./04-model-context-protocol.md)
Extend your agents with standardized tool servers, enabling integration with external systems and services.

---

## Hosted Agents

### What Are Hosted Agents?

Hosted Agents are containerized AI agents running on [Azure Foundry Agent Service](https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/hosted-agents). Instead of running agents in your local application, you deploy them to a managed service where they can:

- **Run autonomously** without a client application
- **Scale automatically** based on demand
- **Maintain persistent state** across invocations
- **Integrate with enterprise systems** securely
- **Enable scheduled and event-driven execution**

Hosted Agents are ideal for production scenarios where you need reliability, scalability, and enterprise deployment patterns.

### Hosted Agent Samples

Explore these samples to see Hosted Agents in action:

| Sample | Description |
|--------|-------------|
| [MAF-HostedAgent-01-TimeZone](../samples/MAF/MAF-HostedAgent-01-TimeZone/) | Simple Hosted Agent that provides timezone information |
| [MAF-HostedAgent-02-MultiAgent](../samples/MAF/MAF-HostedAgent-02-MultiAgent/) | Multi-agent Hosted Agent deployment with specialized roles |
| [DecisionAgent-01-FoundryHosted](../samples/CoreSamples/DecisionAgent-01-FoundryHosted/) | Decision-powered .NET Hosted Agent that routes synthetic support tickets with Microsoft-Decision-1.1 |

**Learn more:** [Hosted Agents on Microsoft Learn](https://learn.microsoft.com/en-us/azure/foundry/agents/concepts/hosted-agents)

---

## Sample Code Reference

Agent Framework samples are in [samples/MAF](../samples/MAF/). Course integrations also appear in [samples/CoreSamples](../samples/CoreSamples/):

| Sample | Description |
|--------|-------------|
| [MAF01](../samples/MAF/MAF01/) | Basic agent with Azure OpenAI |
| [MAF02](../samples/MAF/MAF02/) | Sequential workflow (writer → editor) |
| [MAF-Ollama-01](../samples/MAF/MAF-Ollama-01/) | Agent using local Ollama model |
| [MAF-MultiAgents](../samples/MAF/MAF-MultiAgents/) | Multi-model orchestration demo |
| [MAF-BackgroundResponses-*](../samples/MAF/) | Agents with tools and async responses |
| [MAF-Persisting-*](../samples/MAF/) | Agents with conversation persistence |
| [MAF-HostedAgent-01-TimeZone](../samples/MAF/MAF-HostedAgent-01-TimeZone/) | Hosted Agent: timezone information |
| [MAF-HostedAgent-02-MultiAgent](../samples/MAF/MAF-HostedAgent-02-MultiAgent/) | Hosted Agent: multi-agent orchestration |
| [DecisionAgent-01-FoundryHosted](../samples/CoreSamples/DecisionAgent-01-FoundryHosted/) | Hosted Agent: native decision-powered support routing |

---

## Prerequisites

Before starting this lesson, ensure you have:

- Completed Lessons 1-3 (or understand chat, function calling, and RAG concepts)
- .NET 11 SDK installed
- Access to at least one AI provider:
  - Azure OpenAI / Microsoft Foundry (recommended)
  - Azure OpenAI - Requires Azure subscription
  - Ollama - For local agent execution

---

## Let's Begin

Start with the fundamentals:

[Continue to Part 1: Building Your First Agent →](./01-building-first-agent.md)
