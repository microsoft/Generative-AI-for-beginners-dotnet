using ModelContextProtocol.Client;

namespace HFMCP.GenImage.Web.Services;

public interface IMCPService
{
    Task<IList<McpClientTool>> GetHuggingFaceToolsAsync();
    Task<bool> IsHuggingFaceConfiguredAsync();
}

public class MCPService : IMCPService, IAsyncDisposable
{
    private readonly IAIConfigurationService _configurationService;
    private readonly ILogger<MCPService> _logger;
    private readonly HttpClient _httpClient;
    private McpClient? _mcpClient;

    public MCPService(IAIConfigurationService configurationService, ILogger<MCPService> logger, IHttpClientFactory httpClientFactory)
    {
        _configurationService = configurationService;
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient(AIProviderEndpoints.HttpClientName);
    }

    public async Task<bool> IsHuggingFaceConfiguredAsync()
    {
        var config = await _configurationService.GetConfigurationAsync();
        return !string.IsNullOrEmpty(config.HuggingFaceToken);
    }

    public async Task<IList<McpClientTool>> GetHuggingFaceToolsAsync()
    {
        try
        {
            var config = await _configurationService.GetConfigurationAsync();

            if (string.IsNullOrEmpty(config.HuggingFaceToken))
            {
                return new List<McpClientTool>();
            }

            // Initialize MCP client if not already done
            if (_mcpClient == null)
            {
                var clientTransport = AIProviderEndpoints.CreateHuggingFaceTransport(_httpClient, config.HuggingFaceToken);
                _mcpClient = await McpClient.CreateAsync(clientTransport);
            }

            // Get the available tools
            var tools = await _mcpClient.ListToolsAsync();
            return tools;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting Hugging Face MCP tools");
            return new List<McpClientTool>();
        }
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
}
