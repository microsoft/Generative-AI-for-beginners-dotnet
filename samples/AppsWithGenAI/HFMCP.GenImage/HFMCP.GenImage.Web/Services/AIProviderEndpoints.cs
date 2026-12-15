using ModelContextProtocol.Client;

namespace HFMCP.GenImage.Web.Services;

public sealed class AIProviderEndpoints
{
    public const string AzureConfigurationKey = "AIProviders:AzureOpenAIEndpoint";
    public const string HttpClientName = "AIProviders";

    public AIProviderEndpoints(string? azureEndpoint)
    {
        if (string.IsNullOrEmpty(azureEndpoint))
        {
            return;
        }

        if (!Uri.TryCreate(azureEndpoint, UriKind.Absolute, out var endpoint) ||
            endpoint.Scheme != Uri.UriSchemeHttps ||
            !endpoint.IsDefaultPort ||
            endpoint.HostNameType != UriHostNameType.Dns ||
            endpoint.UserInfo.Length != 0 ||
            endpoint.AbsolutePath != "/" ||
            endpoint.Query.Length != 0 ||
            endpoint.Fragment.Length != 0)
        {
            throw new InvalidOperationException($"{AzureConfigurationKey} must be an HTTPS resource base URL without a path, credentials, query, or fragment.");
        }

        AzureOpenAI = endpoint;
    }

    public Uri? AzureOpenAI { get; }

    public static HttpClientHandler CreateHttpHandler() => new()
    {
        AllowAutoRedirect = false,
        UseCookies = false
    };

    public static HttpClientTransport CreateHuggingFaceTransport(HttpClient httpClient, string token) =>
        new(new HttpClientTransportOptions
        {
            Name = "Hugging Face",
            Endpoint = new Uri("https://huggingface.co/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp,
            AdditionalHeaders = new Dictionary<string, string> { ["Authorization"] = $"Bearer {token}" }
        }, httpClient, ownsHttpClient: false);
}
