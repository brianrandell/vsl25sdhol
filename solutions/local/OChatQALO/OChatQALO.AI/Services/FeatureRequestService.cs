using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace OChatQALO.AI.Services;

public class FeatureRequestService : IFeatureRequestService
{
    private readonly IChatService _chatService;
    private readonly IGitHubMcpService _gitHubMcpService;
    private readonly ILogger<FeatureRequestService> _logger;

    private const string SystemPrompt = @"
You are an expert at analyzing natural language feature requests and converting them into structured GitHub issues.

Your task is to analyze user input and extract the following information:
1. A clear, concise title (max 80 characters)
2. A detailed description with user story format when possible
3. Appropriate labels (choose from: enhancement, feature, bug, documentation, ui/ux, backend, frontend, high-priority, medium-priority, low-priority)
4. Priority level (High, Medium, Low)
5. Category (Feature, Bug, Enhancement, Documentation, UI/UX)

Format your response as JSON with this exact structure:
{
  ""title"": ""Clear, actionable title"",
  ""description"": ""## User Story\n\nAs a [type of user], I want [goal] so that [benefit].\n\n## Acceptance Criteria\n\n- [ ] Criterion 1\n- [ ] Criterion 2\n\n## Additional Details\n\n[Any other relevant information]"",
  ""labels"": [""enhancement"", ""frontend""],
  ""priority"": ""Medium"",
  ""category"": ""Feature"",
  ""isValid"": true,
  ""errorMessage"": null
}

If the input is unclear or insufficient, set isValid to false and provide a helpful errorMessage.

Rules:
- Always include acceptance criteria in the description
- Use user story format when possible
- Be specific and actionable
- Include technical considerations if mentioned
- Suggest appropriate labels based on the request type
";

    public FeatureRequestService(
        IChatService chatService,
        IGitHubMcpService gitHubMcpService,
        ILogger<FeatureRequestService> logger)
    {
        _chatService = chatService;
        _gitHubMcpService = gitHubMcpService;
        _logger = logger;
    }

    public async Task<FeatureRequestResult> ProcessNaturalLanguageRequestAsync(string userInput, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Processing natural language feature request: {UserInput}", userInput);

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, SystemPrompt),
                new(ChatRole.User, $"Please analyze this feature request and convert it to structured format: {userInput}")
            };

            var chatOptions = new ChatOptions
            {
                Temperature = 0.1f // Low temperature for consistent structured output
            };

            var response = await _chatService.GetResponseAsync(messages, chatOptions, cancellationToken);
            
            if (response?.Text is string content)
            {
                // Extract JSON from the response
                var jsonStart = content.IndexOf('{');
                var jsonEnd = content.LastIndexOf('}');
                
                if (jsonStart >= 0 && jsonEnd > jsonStart)
                {
                    var jsonContent = content.Substring(jsonStart, jsonEnd - jsonStart + 1);
                    
                    try
                    {
                        var result = JsonSerializer.Deserialize<FeatureRequestResult>(jsonContent, new JsonSerializerOptions 
                        { 
                            PropertyNameCaseInsensitive = true 
                        });
                        
                        if (result != null)
                        {
                            _logger.LogInformation("Successfully processed feature request: {Title}", result.Title);
                            return result;
                        }
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogWarning(ex, "Failed to deserialize feature request JSON: {Json}", jsonContent);
                    }
                }
            }

            _logger.LogWarning("Failed to process feature request, returning invalid result");
            return new FeatureRequestResult
            {
                IsValid = false,
                ErrorMessage = "Unable to process the feature request. Please provide more details about what you'd like to see implemented."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing natural language feature request");
            return new FeatureRequestResult
            {
                IsValid = false,
                ErrorMessage = $"An error occurred while processing your request: {ex.Message}"
            };
        }
    }

    public async Task<string> CreateGitHubIssueAsync(FeatureRequestResult featureRequest, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!featureRequest.IsValid)
            {
                throw new ArgumentException("Cannot create GitHub issue from invalid feature request", nameof(featureRequest));
            }

            _logger.LogInformation("Creating GitHub issue for feature request: {Title}", featureRequest.Title);

            var issueUrl = await _gitHubMcpService.CreateIssueAsync(
                featureRequest.Title,
                featureRequest.Description,
                featureRequest.Labels,
                cancellationToken);

            _logger.LogInformation("Successfully created GitHub issue: {IssueUrl}", issueUrl);
            return issueUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GitHub issue for feature request: {Title}", featureRequest.Title);
            throw;
        }
    }
}