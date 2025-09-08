using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Text.Json;

namespace OChatQALO.AI.Services;

/// <summary>
/// Provides MCP (Model Context Protocol) GitHub integration tools for chat AI functions
/// </summary>
public class McpChatTools
{
    private readonly IFeatureRequestService _featureRequestService;
    private readonly IGitHubMcpService _gitHubMcpService;
    private readonly ILogger<McpChatTools> _logger;

    public McpChatTools(
        IFeatureRequestService featureRequestService,
        IGitHubMcpService gitHubMcpService,
        ILogger<McpChatTools> logger)
    {
        _featureRequestService = featureRequestService;
        _gitHubMcpService = gitHubMcpService;
        _logger = logger;
    }

    /// <summary>
    /// Creates AI functions for MCP GitHub integration that can be used in chat
    /// </summary>
    public static IEnumerable<AIFunction> CreateMcpChatFunctions(
        IFeatureRequestService featureRequestService,
        IGitHubMcpService gitHubMcpService,
        ILogger<McpChatTools> logger)
    {
        var tools = new McpChatTools(featureRequestService, gitHubMcpService, logger);
        
        return new[]
        {
            AIFunctionFactory.Create(tools.CreateGitHubIssueFromRequestAsync),
            AIFunctionFactory.Create(tools.TestMcpConnectionAsync),
            AIFunctionFactory.Create(tools.ProcessFeatureRequestAsync),
            AIFunctionFactory.Create(tools.ListGitHubIssuesAsync),
            AIFunctionFactory.Create(tools.GetAvailableMcpToolsAsync)
        };
    }

    [Description("Creates a GitHub issue from a natural language feature request. Use this when users ask to create issues, feature requests, or file bugs.")]
    public async Task<string> CreateGitHubIssueFromRequestAsync(
        [Description("The natural language feature request or issue description from the user")] 
        string userRequest,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Processing GitHub issue creation from chat: {Request}", userRequest);

            // First, process the natural language request into a structured format
            var featureRequest = await _featureRequestService.ProcessNaturalLanguageRequestAsync(
                userRequest, cancellationToken);

            if (!featureRequest.IsValid)
            {
                return $"❌ Could not process your request: {featureRequest.ErrorMessage}. Please try rephrasing your feature request with more specific details.";
            }

            // Create the GitHub issue
            var issueUrl = await _featureRequestService.CreateGitHubIssueAsync(featureRequest, cancellationToken);
            
            // Return a natural text response with the link
            var labelsText = featureRequest.Labels.Length > 0 ? $" with labels: {string.Join(", ", featureRequest.Labels)}" : "";
            
            var responseText = $"✅ **GitHub Issue Created Successfully!**\n\n" +
                   $"**Title:** {featureRequest.Title}\n" +
                   $"**Priority:** {featureRequest.Priority}\n" +
                   $"**Category:** {featureRequest.Category}\n" +
                   $"{labelsText}\n\n" +
                   $"🔗 **View Issue:** {issueUrl}\n\n" +
                   $"The issue has been created in your GitHub repository and is now ready for development!";
            
            _logger.LogInformation("CreateGitHubIssueFromRequestAsync returning: {Response}", responseText);
            return responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GitHub issue from chat request: {Request}", userRequest);
            return $"❌ Failed to create GitHub issue: {ex.Message}. Please check your GitHub MCP configuration.";
        }
    }

    [Description("Processes a feature request into structured format without creating an issue. Use this to show users what the issue would look like before creation.")]
    public async Task<string> ProcessFeatureRequestAsync(
        [Description("The natural language feature request to process and structure")] 
        string userRequest,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Processing feature request preview from chat: {Request}", userRequest);

            var featureRequest = await _featureRequestService.ProcessNaturalLanguageRequestAsync(
                userRequest, cancellationToken);

            if (!featureRequest.IsValid)
            {
                return $"❌ Could not process your request: {featureRequest.ErrorMessage}";
            }

            var result = new
            {
                success = true,
                preview = true,
                title = featureRequest.Title,
                description = featureRequest.Description,
                labels = featureRequest.Labels,
                priority = featureRequest.Priority,
                category = featureRequest.Category
            };

            return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing feature request from chat: {Request}", userRequest);
            return $"❌ Failed to process feature request: {ex.Message}";
        }
    }

    [Description("Tests the connection to GitHub MCP server. Use this to verify GitHub integration is working.")]
    public async Task<string> TestMcpConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Testing GitHub MCP connection from chat");

            var isConnected = await _gitHubMcpService.TestConnectionAsync(cancellationToken);
            
            if (isConnected)
            {
                return "✅ GitHub MCP Server connection successful! You can now create GitHub issues directly from chat.";
            }
            else
            {
                return "❌ GitHub MCP Server connection failed. Please check your GitHub Personal Access Token and repository configuration.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing GitHub MCP connection from chat");
            return $"❌ GitHub MCP connection error: {ex.Message}. Please verify your GitHub configuration.";
        }
    }

    [Description("Lists recent GitHub issues from the configured repository. Use this when users ask to see issues, list issues, or check on existing issues.")]
    public async Task<string> ListGitHubIssuesAsync(
        [Description("The state of issues to retrieve (e.g., 'open', 'closed', 'all')")] 
        string state = "open",
        [Description("Maximum number of issues to return (default: 10)")] 
        string maxCount = "10",
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Parse and validate maxCount parameter
            if (!int.TryParse(maxCount, out var parsedMaxCount) || parsedMaxCount <= 0)
            {
                parsedMaxCount = 10; // Default value
            }
            
            _logger.LogInformation("Listing GitHub issues from chat - State: {State}, Max: {MaxCount}", state, parsedMaxCount);

            var raw = await _gitHubMcpService.ListIssuesAsync(state, parsedMaxCount, cancellationToken);
            var (owner, repo) = ParseOwnerRepo(_gitHubMcpService.GetTargetRepository());
            var issues = ExtractIssues(raw);
            if (issues is not null && issues.Count > 0 && !string.IsNullOrEmpty(owner) && !string.IsNullOrEmpty(repo))
            {
                var table = BuildIssuesMarkdownTable(issues, owner!, repo!);
                var note = "\n\nNote: Links open on GitHub.";
                _logger.LogInformation("ListGitHubIssuesAsync returning formatted issues table");
                return table + note;
            }

            var responseText = $"**GitHub Issues ({state}):**\n\n{raw}";
            _logger.LogInformation("ListGitHubIssuesAsync returning raw issues payload");
            return responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing GitHub issues from chat");
            return $"❌ Failed to list GitHub issues: {ex.Message}. Please check your GitHub MCP configuration and ensure you have access to the repository.";
        }
    }

    [Description("Gets the list of available GitHub MCP tools. Use this when you want to debug or see what GitHub operations are available.")]
    public async Task<string> GetAvailableMcpToolsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting available GitHub MCP tools from chat");

            var toolsResult = await _gitHubMcpService.GetAvailableMcpToolsAsync(cancellationToken);
            
            var responseText = $"🔧 **GitHub MCP Server Tools:**\n\n{toolsResult}";
            
            _logger.LogInformation("GetAvailableMcpToolsAsync returning tools list");
            return responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available GitHub MCP tools from chat");
            return $"❌ Failed to get available GitHub MCP tools: {ex.Message}. Please check your GitHub MCP configuration.";
        }
    }

    private static (string? owner, string? repo) ParseOwnerRepo(string? targetRepository)
    {
        if (string.IsNullOrWhiteSpace(targetRepository)) return (null, null);
        var parts = targetRepository.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 2) return (parts[0], parts[1]);
        return (null, null);
    }

    private static List<IssueRow>? ExtractIssues(string raw)
    {
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("content", out var contentArray) &&
                contentArray.ValueKind == System.Text.Json.JsonValueKind.Array && contentArray.GetArrayLength() > 0)
            {
                var text = contentArray[0].GetProperty("text").GetString() ?? string.Empty;
                using var inner = System.Text.Json.JsonDocument.Parse(text);
                if (inner.RootElement.TryGetProperty("issues", out var issuesArray) && issuesArray.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    var rows = new List<IssueRow>();
                    foreach (var item in issuesArray.EnumerateArray())
                    {
                        var number = item.GetProperty("number").GetInt32();
                        var title = item.GetProperty("title").GetString() ?? string.Empty;
                        var createdAt = item.TryGetProperty("created_at", out var ca) ? ca.GetString() ?? "" : "";
                        var user = item.TryGetProperty("user", out var u) && u.TryGetProperty("login", out var login) ? login.GetString() ?? "" : "";
                        rows.Add(new IssueRow(number, title, createdAt, user));
                    }
                    return rows;
                }
            }
        }
        catch
        {
        }
        return null;
    }

    private static string BuildIssuesMarkdownTable(List<IssueRow> issues, string owner, string repo)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("| Issue Number | Title | Created At | User |");
        sb.AppendLine("|--------------|-------|------------|------|");
        foreach (var i in issues)
        {
            var url = $"https://github.com/{owner}/{repo}/issues/{i.Number}";
            var date = i.CreatedAt is { Length: > 9 } ? i.CreatedAt[..10] : i.CreatedAt;
            sb.AppendLine($"| [#{i.Number}]({url}) | {EscapePipes(i.Title)} | {date} | {i.User} |");
        }
        return sb.ToString();
    }

    private static string EscapePipes(string input) => input.Replace("|", "\\|");

    private record IssueRow(int Number, string Title, string CreatedAt, string User);
}
