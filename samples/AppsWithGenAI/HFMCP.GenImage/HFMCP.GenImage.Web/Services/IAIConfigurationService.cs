using System.ComponentModel.DataAnnotations;

namespace HFMCP.GenImage.Web.Services;

public interface IAIConfigurationService
{
    Task<AIConfiguration> GetConfigurationAsync();
    Task SaveConfigurationAsync(AIConfiguration configuration);
    Task<bool> IsConfigurationValidAsync();
}

public class AIConfiguration
{
    [Required(ErrorMessage = "Hugging Face Access Token is required")]
    public string HuggingFaceToken { get; set; } = string.Empty;

    public string ModelName { get; set; } = "gpt-5-mini";

    // Optional GitHub token setting
    public string? GitHubToken { get; set; } = string.Empty;

    // Optional Microsoft Foundry settings
    public string? AzureOpenAIApiKey { get; set; }
}
