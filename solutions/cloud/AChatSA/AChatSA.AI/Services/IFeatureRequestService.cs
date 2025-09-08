namespace AChatSA.AI.Services;

public interface IFeatureRequestService
{
    Task<FeatureRequestResult> ProcessNaturalLanguageRequestAsync(string userInput, CancellationToken cancellationToken = default);
    Task<string> CreateGitHubIssueAsync(FeatureRequestResult featureRequest, CancellationToken cancellationToken = default);
}

public class FeatureRequestResult
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string[] Labels { get; set; } = Array.Empty<string>();
    public string Priority { get; set; } = "Medium";
    public string Category { get; set; } = "Feature";
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
}

