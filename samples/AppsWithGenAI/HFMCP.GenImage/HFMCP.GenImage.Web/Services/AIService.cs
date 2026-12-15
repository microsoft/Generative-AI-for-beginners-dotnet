using HFMCP.GenImage.Web.Services;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Azure.AI.OpenAI;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Text;
using System.Text.Json;

namespace HFMCP.GenImage.Web.Services;

public class AIService : IAIService, IAsyncDisposable
{
    private readonly IAIConfigurationService _configurationService;
    private readonly ILogger<AIService> _logger;
    private readonly HttpClient _httpClient;
    private readonly AIProviderEndpoints _endpoints;
    private McpClient? _mcpClient;

    public AIService(IAIConfigurationService configurationService, ILogger<AIService> logger, HttpClient httpClient, AIProviderEndpoints endpoints)
    {
        _configurationService = configurationService;
        _logger = logger;
        _httpClient = httpClient;
        _endpoints = endpoints;
    }

    public async Task<bool> IsConfiguredAsync()
    {
        return await _configurationService.IsConfigurationValidAsync();
    }

    public async Task<AIResponse> SendMessageAsync(string message, CancellationToken cancellationToken = default)
    {
        try
        {
            var config = await _configurationService.GetConfigurationAsync();

            if (string.IsNullOrEmpty(config.HuggingFaceToken))
            {
                return new AIResponse
                {
                    IsError = true,
                    ErrorMessage = "AI configuration is incomplete. Please configure your Hugging Face token in Settings. Azure OpenAI is also required for chat functionality."
                };
            }

            if (_endpoints.AzureOpenAI is not { } endpoint || string.IsNullOrEmpty(config.AzureOpenAIApiKey))
            {
                return new AIResponse
                {
                    IsError = true,
                    ErrorMessage = "Set AIProviders__AzureOpenAIEndpoint on the server and enter the Azure OpenAI API key in Settings."
                };
            }

            // Initialize MCP client for Hugging Face tools
            await InitializeMCPClientAsync(config);

            // Get MCP tools
            var tools = await GetMCPToolsAsync();

            // Get the appropriate chat client
            using IChatClient chatClient = CreateAzureOpenAIChatClient(endpoint, config.AzureOpenAIApiKey, config.ModelName);

            // Create chat options with MCP tools
            var chatOptions = new ChatOptions
            {
                Tools = [.. tools],
                ModelId = config.ModelName
            };

            // Send message with MCP tool support
            var response = await chatClient.GetResponseAsync(message, chatOptions, cancellationToken);

            var responseText = response.Text ?? "No response received";
            var imageUrls = ExtractImageUrls(responseText);

            return new AIResponse
            {
                TextContent = responseText,
                ImageUrls = imageUrls,
                IsError = false
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to AI service with MCP");
            return new AIResponse
            {
                IsError = true,
                ErrorMessage = "The AI request failed. Check the provider configuration and server logs."
            };
        }
    }

    private async Task InitializeMCPClientAsync(AIConfiguration config)
    {
        if (_mcpClient != null) return;

        try
        {
            var clientTransport = AIProviderEndpoints.CreateHuggingFaceTransport(_httpClient, config.HuggingFaceToken);

            _mcpClient = await McpClient.CreateAsync(clientTransport);
            _logger.LogInformation("MCP client initialized successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize MCP client");
            throw;
        }
    }

    private async Task<IList<McpClientTool>> GetMCPToolsAsync()
    {
        if (_mcpClient == null) return new List<McpClientTool>();

        try
        {
            var tools = await _mcpClient.ListToolsAsync();
            _logger.LogInformation($"Retrieved {tools.Count} MCP tools");
            return tools;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving MCP tools");
            return new List<McpClientTool>();
        }
    }

    private IChatClient CreateAzureOpenAIChatClient(Uri endpoint, string apiKey, string modelName)
    {
        var azureClient = new AzureOpenAIClient(endpoint, new ApiKeyCredential(apiKey), new AzureOpenAIClientOptions
        {
            Transport = new HttpClientPipelineTransport(_httpClient)
        });
        return azureClient.GetChatClient(modelName).AsIChatClient()
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_mcpClient is not null)
            {
                await _mcpClient.DisposeAsync();
            }
        }
        finally
        {
            _httpClient.Dispose();
        }
    }

    private List<string> ExtractImageUrls(string responseText)
    {
        var imageUrls = new List<string>();

        if (string.IsNullOrEmpty(responseText))
            return imageUrls;

        try
        {
            // Pattern to match markdown image syntax: ![alt text](url)
            var markdownImagePattern = @"!\[.*?\]\((https?://[^\s\)]+(?:\.(jpg|jpeg|png|gif|bmp|webp|svg))?)\)";
            var markdownMatches = System.Text.RegularExpressions.Regex.Matches(responseText, markdownImagePattern,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            foreach (System.Text.RegularExpressions.Match match in markdownMatches)
            {
                if (match.Groups.Count > 1)
                {
                    var url = match.Groups[1].Value;
                    if (!imageUrls.Contains(url))
                        imageUrls.Add(url);
                }
            }

            // Pattern to match direct HTTP/HTTPS URLs that end with image extensions
            var directImagePattern = @"(https?://[^\s]+\.(?:jpg|jpeg|png|gif|bmp|webp|svg))";
            var directMatches = System.Text.RegularExpressions.Regex.Matches(responseText, directImagePattern,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            foreach (System.Text.RegularExpressions.Match match in directMatches)
            {
                var url = match.Groups[1].Value;
                if (!imageUrls.Contains(url))
                    imageUrls.Add(url);
            }

            // Pattern to match Hugging Face specific URLs (like the one in the example)
            var huggingFacePattern = @"(https?://[^\s]*\.hf\.space[^\s]*\.(?:jpg|jpeg|png|gif|bmp|webp|svg)[^\s]*)";
            var hfMatches = System.Text.RegularExpressions.Regex.Matches(responseText, huggingFacePattern,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            foreach (System.Text.RegularExpressions.Match match in hfMatches)
            {
                var url = match.Groups[1].Value;
                // Clean up any trailing punctuation or characters
                url = System.Text.RegularExpressions.Regex.Replace(url, @"[^\w\-\./?=&:]+$", "");
                if (!imageUrls.Contains(url))
                    imageUrls.Add(url);
            }

            _logger.LogInformation($"Extracted {imageUrls.Count} image URLs from response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extracting image URLs from response");
        }

        return imageUrls;
    }
}

// Response models for Azure OpenAI API
public class AzureOpenAIResponse
{
    public Choice[]? choices { get; set; }
}



public class Choice
{
    public Message? message { get; set; }
}

public class Message
{
    public string? content { get; set; }
}
