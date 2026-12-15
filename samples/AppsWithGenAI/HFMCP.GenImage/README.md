
# HFMCP.GenImage: AI-Powered .NET Aspire Application

> **Note:** This solution was created using [this GenAI prompt](https://gist.github.com/elbruno/f9d592756bd0db8d9fe7b5f969f87a8d) and GitHub Copilot Agent Mode. It demonstrates how to build a modern .NET Aspire app with AI chat capabilities using the Hugging Face MCP Server.

**HFMCP.GenImage** is a .NET Aspire solution that brings AI-powered chat to your browser. The solution is designed for extensibility, security, and a great developer experience.

![Demo of the app generating an image](./images/HFMCP-Demo01.gif)

---

## Solution Structure

- **HFMCP.GenImage.AppHost**: Aspire orchestration project. Launches and manages the solution.
- **HFMCP.GenImage.ApiService**: API service that handles requests between the web UI and AI models.
- **HFMCP.GenImage.ServiceDefaults**: Shared configuration and service defaults for the solution.
- **HFMCP.GenImage.Web**: Blazor web application providing the AI chat interface and settings UI.

---

## Requirements

- [.NET 11.0 or newer](https://dotnet.microsoft.com/download/)
- An Azure OpenAI resource endpoint, API key, and chat model deployment that supports tool calling
- [Hugging Face Access Token](https://huggingface.co/docs/hub/security-tokens)
- Visual Studio 2022 or VS Code with C# extension

## Setup

### 1. Clone the repository

```bash
git clone <repository-url>
cd /05-AppCreatedWithGenAI/HFMCP.GenImage/HFMCP.GenImage.AppHost
```

### 2. Build the solution

```bash
dotnet restore
dotnet build
```

### 3. Configure the Azure OpenAI endpoint and run the application

Set `AIProviders:AzureOpenAIEndpoint` in the web project's server configuration, or set
`AIProviders__AzureOpenAIEndpoint` in the web process environment. Use the resource's HTTPS base
URL (for example, `https://your-resource.openai.azure.com/`), not a deployment or API path.
In PowerShell, set the variable before starting the AppHost:

```powershell
$env:AIProviders__AzureOpenAIEndpoint = "https://your-resource.openai.azure.com/"
dotnet run
```

The Aspire dashboard and web application will be available at the URLs shown in the console output (e.g., `https://localhost:17147`).

### 4. Configure AI Services

1. Open the web application and go to the **Settings** page.
1. Enter your **Hugging Face Access Token**.
1. Enter your **Azure OpenAI API key**.
1. Enter the name of your **Azure OpenAI model deployment**.
1. Save the configuration.

Previously saved endpoint URLs are ignored. If you previously entered an Azure OpenAI
endpoint in the browser, set it in server configuration and restart the app. Hugging Face
requests always use the [official MCP endpoint](https://huggingface.co/mcp); the sample
does not support custom Hugging Face MCP endpoints. Neither provider follows HTTP redirects.

---

## Usage

**Chat Controls:**

- Type your message and press **Enter** to chat with the AI
- Go to **Settings** to change model or token
- Provider endpoints are controlled by the server, not the Settings page

**Supported Models:**

- Azure OpenAI deployments that support function calling

You can switch models at any time from the Settings page.
