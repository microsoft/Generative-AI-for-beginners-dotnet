using System.Net;
using System.Text;
using System.Text.Json;
using HFMCP.GenImage.Web.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace HFMCP.GenImage.Tests;

public class ProviderRequestTests
{
    [Fact]
    public async Task LegacySettingsCannotSelectChatOrMcpDestinations()
    {
        var handler = new ProviderHandler();
        await using var service = new AIService(new LegacyConfiguration(), new TestLogger<AIService>(),
            new HttpClient(handler), new AIProviderEndpoints("https://course.openai.azure.com/"));

        var response = await service.SendMessageAsync("Hello");

        Assert.False(response.IsError, response.ErrorMessage);
        Assert.Equal("Hello from the test provider", response.TextContent);
        var mcpRequests = handler.Requests.Where(request => request.Uri.Host != "course.openai.azure.com").ToList();
        Assert.NotEmpty(mcpRequests);
        Assert.All(mcpRequests, AssertHuggingFaceRequest);
        var chatRequest = Assert.Single(handler.Requests, request => request.Uri.Host == "course.openai.azure.com");
        Assert.StartsWith("/openai/deployments/", chatRequest.Uri.AbsolutePath);
        Assert.Equal("azure-test", chatRequest.ApiKey);
        Assert.Null(chatRequest.Token);
    }

    [Fact]
    public async Task ToolDiscoveryUsesOfficialEndpointWithLegacySettings()
    {
        var handler = new ProviderHandler();
        await using var service = new MCPService(new LegacyConfiguration(), new TestLogger<MCPService>(),
            new StubHttpClientFactory(handler));

        Assert.Single(await service.GetHuggingFaceToolsAsync());
        Assert.NotEmpty(handler.Requests);
        Assert.All(handler.Requests, AssertHuggingFaceRequest);
    }

    [Fact]
    public async Task MissingServerEndpointRejectsLegacySettingsBeforeRequests()
    {
        var handler = new ProviderHandler();
        await using var service = new AIService(new LegacyConfiguration(), NullLogger<AIService>.Instance,
            new HttpClient(handler), new AIProviderEndpoints(""));

        var response = await service.SendMessageAsync("Hello");

        Assert.True(response.IsError);
        Assert.Contains("AIProviders__AzureOpenAIEndpoint", response.ErrorMessage);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("http://course.openai.azure.com/")]
    [InlineData("https://course.openai.azure.com/openai/deployments/")]
    [InlineData("https://course.openai.azure.com/?parameter=value")]
    public void InvalidServerEndpointFailsWithSetupGuidance(string endpoint)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => new AIProviderEndpoints(endpoint));
        Assert.Contains("AIProviders:AzureOpenAIEndpoint", exception.Message);
        Assert.DoesNotContain(endpoint, exception.Message);
    }

    [Fact]
    public async Task ProviderHttpHandlerReturnsRedirectInsteadOfFollowingIt()
    {
        var builder = WebApplication.CreateSlimBuilder();
        await using var app = builder.Build();
        app.Urls.Add("http://127.0.0.1:0");
        app.MapGet("/first", () => Results.Redirect("/second"));
        app.MapGet("/second", () => "Redirect followed");
        await app.StartAsync();

        using var client = new HttpClient(AIProviderEndpoints.CreateHttpHandler())
        {
            BaseAddress = new Uri(app.Urls.Single())
        };
        using var response = await client.GetAsync("/first");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static void AssertHuggingFaceRequest((Uri Uri, string? Token, string? ApiKey) request)
    {
        Assert.Equal(new Uri("https://huggingface.co/mcp"), request.Uri);
        Assert.Equal("Bearer hf-test", request.Token);
        Assert.Null(request.ApiKey);
    }

    private sealed class LegacyConfiguration : IAIConfigurationService
    {
        public Task<AIConfiguration> GetConfigurationAsync() => Task.FromResult(JsonSerializer.Deserialize<AIConfiguration>(
            """
            {
                "HuggingFaceToken": "hf-test",
                "HuggingFaceMCPServer": "https://previous.example/mcp",
                "AzureOpenAIEndpoint": "https://previous.example/",
                "AzureOpenAIApiKey": "azure-test",
                "ModelName": "course-model"
            }
            """) ?? throw new InvalidOperationException("Invalid test configuration."));

        public Task SaveConfigurationAsync(AIConfiguration configuration) => throw new NotSupportedException();
        public Task<bool> IsConfigurationValidAsync() => Task.FromResult(true);
    }

    private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(handler);
    }

    private sealed class TestLogger<T> : ILogger<T>
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
            {
                throw new InvalidOperationException(formatter(state, exception), exception);
            }
        }
    }

    private sealed class ProviderHandler : HttpMessageHandler
    {
        public List<(Uri Uri, string? Token, string? ApiKey)> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = Assert.IsType<Uri>(request.RequestUri);
            Requests.Add((uri, request.Headers.Authorization?.ToString(),
                request.Headers.TryGetValues("api-key", out var keys) ? Assert.Single(keys) : null));

            if (uri.Host == "course.openai.azure.com")
            {
                return Json("""
                    {"id":"chat-test","object":"chat.completion","created":1,"model":"course-model",
                     "choices":[{"index":0,"message":{"role":"assistant","content":"Hello from the test provider"},"finish_reason":"stop"}]}
                    """);
            }

            Assert.Equal("huggingface.co", uri.Host);
            using var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
            var message = body.RootElement;
            var method = message.GetProperty("method").GetString();
            if (method == "notifications/initialized")
            {
                return new HttpResponseMessage(HttpStatusCode.Accepted);
            }

            var id = message.GetProperty("id").GetRawText();
            if (method == "server/discover")
            {
                return Json($$$"""{"jsonrpc":"2.0","id":{{{id}}},"error":{"code":-32601,"message":"Method not found"}}""");
            }

            var result = method switch
            {
                "initialize" => """
                    {"protocolVersion":"2025-03-26","capabilities":{"tools":{}},"serverInfo":{"name":"stub","version":"1"}}
                    """,
                "tools/list" => """
                    {"tools":[{"name":"example","description":"Example tool","inputSchema":{"type":"object"}}]}
                    """,
                _ => throw new InvalidOperationException($"Unexpected MCP method: {method}")
            };
            return Json($$"""{"jsonrpc":"2.0","id":{{id}},"result":{{result}}}""");
        }

        private static HttpResponseMessage Json(string content) => new(HttpStatusCode.OK)
        {
            Content = new StringContent(content, Encoding.UTF8, "application/json")
        };
    }
}
