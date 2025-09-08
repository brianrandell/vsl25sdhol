using System.ComponentModel;
using System.Text.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace AChatSA.AI.Services;

public class McpChatTools
{
    private readonly ILogger<McpChatTools> _logger;
    private readonly IGitHubMcpService _gitHubMcpService;
    private readonly IFeatureRequestService _featureRequestService;

    public McpChatTools(
        ILogger<McpChatTools> logger,
        IGitHubMcpService gitHubMcpService,
        IFeatureRequestService featureRequestService)
    {
        _logger = logger;
        _gitHubMcpService = gitHubMcpService;
        _featureRequestService = featureRequestService;
    }

    public static IEnumerable<AIFunction> CreateMcpChatFunctions(
        IFeatureRequestService featureRequestService,
        IGitHubMcpService gitHubMcpService,
        ILogger<McpChatTools> logger)
    {
        var tools = new McpChatTools(logger, gitHubMcpService, featureRequestService);
        return new[]
        {
            AIFunctionFactory.Create(tools.CreateGitHubIssueAsync),
            AIFunctionFactory.Create(tools.TestMcpConnectionAsync),
            AIFunctionFactory.Create(tools.ProcessFeatureRequestAsync),
            AIFunctionFactory.Create(tools.ListGitHubIssuesAsync),
            AIFunctionFactory.Create(tools.GetAvailableMcpToolsAsync)
        };
    }

    [Description("Creates a GitHub issue from a structured feature request. Use after processing natural language with ProcessFeatureRequestAsync.")]
    public async Task<string> CreateGitHubIssueAsync(
        [Description("The JSON string of a FeatureRequestResult containing title, description, labels, etc.")] string featureRequestJson,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating GitHub issue from structured feature request JSON");
            var featureRequest = JsonSerializer.Deserialize<FeatureRequestResult>(featureRequestJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (featureRequest is null || !featureRequest.IsValid)
            {
                return "❌ Invalid feature request JSON or missing required fields.";
            }
            var url = await _featureRequestService.CreateGitHubIssueAsync(featureRequest, cancellationToken);
            return $"✅ Created GitHub issue: {url}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GitHub issue from chat tool");
            return $"❌ Failed to create GitHub issue: {ex.Message}";
        }
    }

    [Description("Processes a natural language feature request and returns a structured preview JSON.")]
    public async Task<string> ProcessFeatureRequestAsync(
        [Description("The natural language feature request to process and structure")] string userRequest,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Processing feature request preview from chat: {Request}", userRequest);
            var featureRequest = await _featureRequestService.ProcessNaturalLanguageRequestAsync(userRequest, cancellationToken);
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

    [Description("Tests the connection to GitHub MCP server.")]
    public async Task<string> TestMcpConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Testing GitHub MCP connection from chat");
            var isConnected = await _gitHubMcpService.TestConnectionAsync(cancellationToken);
            return isConnected
                ? "✅ GitHub MCP Server connection successful!"
                : "❌ GitHub MCP Server connection failed. Please check configuration.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing GitHub MCP connection from chat");
            return $"❌ GitHub MCP connection error: {ex.Message}.";
        }
    }

    [Description("Lists recent GitHub issues from the configured repository.")]
    public async Task<string> ListGitHubIssuesAsync(
        [Description("The state of issues to retrieve (e.g., 'open', 'closed', 'all')")] string state = "open",
        [Description("Maximum number of issues to return (default: 10)")] string maxCount = "10",
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!int.TryParse(maxCount, out var parsedMaxCount) || parsedMaxCount <= 0)
            {
                parsedMaxCount = 10;
            }
            _logger.LogInformation("Listing GitHub issues from chat - State: {State}, Max: {MaxCount}", state, parsedMaxCount);

            var raw = await _gitHubMcpService.ListIssuesAsync(state, parsedMaxCount, cancellationToken);

            // The MCP server typically returns a wrapper with result.content[0].text as JSON
            // Try to extract that JSON and render a markdown table with clickable links
            var (owner, repo) = ParseOwnerRepo(_gitHubMcpService.GetTargetRepository());
            var issues = ExtractIssues(raw);
            if (issues is not null && issues.Count > 0 && !string.IsNullOrEmpty(owner) && !string.IsNullOrEmpty(repo))
            {
                var table = BuildIssuesMarkdownTable(issues, owner!, repo!);
                var note = "\n\nNote: Links open on GitHub.";
                return table + note;
            }

            // Fallback to raw content if parsing failed
            return $"**GitHub Issues ({state}):**\n\n{raw}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing GitHub issues from chat");
            return $"❌ Failed to list GitHub issues: {ex.Message}.";
        }
    }

    [Description("Gets the list of available GitHub MCP tools.")]
    public async Task<string> GetAvailableMcpToolsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting available GitHub MCP tools from chat");
            var toolsResult = await _gitHubMcpService.GetAvailableMcpToolsAsync(cancellationToken);
            return $"🔧 **GitHub MCP Server Tools:**\n\n{toolsResult}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available GitHub MCP tools from chat");
            return $"❌ Failed to get available GitHub MCP tools: {ex.Message}.";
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
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("content", out var contentArray) &&
                contentArray.ValueKind == JsonValueKind.Array && contentArray.GetArrayLength() > 0)
            {
                var text = contentArray[0].GetProperty("text").GetString() ?? string.Empty;
                using var inner = JsonDocument.Parse(text);
                if (inner.RootElement.TryGetProperty("issues", out var issuesArray) && issuesArray.ValueKind == JsonValueKind.Array)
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
            // ignore parse errors and fall back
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
            sb.AppendLine($"| #{i.Number} | [{EscapePipes(i.Title)}]({url}) | {date} | {i.User} |");
        }
        return sb.ToString();
    }

    private static string EscapePipes(string input) => input.Replace("|", "\\|");

    private record IssueRow(int Number, string Title, string CreatedAt, string User);
}
