using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AChatSA.AI.Services;

public class GitHubMcpService : IGitHubMcpService
{
    private readonly ILogger<GitHubMcpService> _logger;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly string _mcpServerUrl;
    private readonly string? _targetRepository;
    private readonly string? _personalAccessToken;
    private string? _sessionId;

    public GitHubMcpService(
        ILogger<GitHubMcpService> logger,
        IConfiguration configuration,
        HttpClient httpClient)
    {
        _logger = logger;
        _configuration = configuration;
        _httpClient = httpClient;
        
        _mcpServerUrl = _configuration["GitHub:McpServerUrl"] ?? "https://api.githubcopilot.com/mcp/";
        _targetRepository = _configuration["GitHub:TargetRepository"];
        _personalAccessToken = _configuration["GitHub:PersonalAccessToken"];

        // Only configure if we have a token; otherwise tool usage will be disabled until configured
        if (!string.IsNullOrEmpty(_personalAccessToken))
        {
            ConfigureHttpClient();
        }
    }

    private void ConfigureHttpClient()
    {
        _httpClient.DefaultRequestHeaders.Clear();
        if (!string.IsNullOrEmpty(_personalAccessToken))
        {
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_personalAccessToken}");
        }
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "AChatSA-MCP-Client/1.0");
    }

    private async Task<bool> EnsureSessionAsync(CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            _logger.LogWarning("GitHub MCP is not configured. Set GitHub:TargetRepository and GitHub:PersonalAccessToken.");
            return false;
        }
        if (!string.IsNullOrEmpty(_sessionId))
            return true;

        try
        {
            _logger.LogInformation("Initializing MCP session with GitHub server");

            var initializeRequest = new
            {
                jsonrpc = "2.0",
                id = 1,
                method = "initialize",
                @params = new
                {
                    protocolVersion = "2024-11-05",
                    capabilities = new
                    {
                        tools = new { }
                    },
                    clientInfo = new
                    {
                        name = "AChatSA-MCP-Client",
                        version = "1.0"
                    }
                }
            };

            var requestContent = JsonSerializer.Serialize(initializeRequest);
            var httpContent = new StringContent(requestContent, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_mcpServerUrl, httpContent, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("MCP initialization response: {Response}", responseContent);
                
                if (response.Headers.TryGetValues("Mcp-Session-Id", out var sessionIds))
                {
                    _sessionId = sessionIds.First();
                    _logger.LogInformation("MCP session initialized with ID: {SessionId}", _sessionId);
                    return true;
                }
                else
                {
                    _logger.LogWarning("No session ID returned from MCP server");
                    return false;
                }
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Failed to initialize MCP session. Status: {StatusCode}, Response: {Response}", 
                response.StatusCode, errorContent);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing MCP session");
            return false;
        }
    }

    private bool IsConfigured() => !string.IsNullOrEmpty(_targetRepository) && !string.IsNullOrEmpty(_personalAccessToken);

    public async Task<string> CreateIssueAsync(string title, string body, string[]? labels = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating GitHub issue: {Title} in repository {Repository}", title, _targetRepository);

            if (!await EnsureSessionAsync(cancellationToken))
            {
                throw new InvalidOperationException("GitHub MCP not configured or session could not be established");
            }

            var repoParts = _targetRepository!.Split('/');
            if (repoParts.Length != 2)
            {
                throw new InvalidOperationException($"Invalid repository format: {_targetRepository}. Expected 'owner/repo'");
            }

            var toolCallRequest = new
            {
                jsonrpc = "2.0",
                id = 2,
                method = "tools/call",
                @params = new
                {
                    name = "create_issue",
                    arguments = new
                    {
                        owner = repoParts[0],
                        repo = repoParts[1],
                        title,
                        body,
                        labels = labels ?? Array.Empty<string>()
                    }
                }
            };

            var requestContent = JsonSerializer.Serialize(toolCallRequest);
            var httpContent = new StringContent(requestContent, System.Text.Encoding.UTF8, "application/json");
            
            if (!string.IsNullOrEmpty(_sessionId))
            {
                httpContent.Headers.Add("mcp-session-id", _sessionId);
            }

            var response = await _httpClient.PostAsync(_mcpServerUrl, httpContent, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);
                
                if (result.TryGetProperty("result", out var resultElement))
                {
                    if (resultElement.TryGetProperty("content", out var contentArray) &&
                        contentArray.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var content in contentArray.EnumerateArray())
                        {
                            if (content.TryGetProperty("text", out var textElement))
                            {
                                var text = textElement.GetString() ?? "";
                                if (text.Contains("https://github.com/") && text.Contains("/issues/"))
                                {
                                    var lines = text.Split('\n');
                                    foreach (var line in lines)
                                    {
                                        if (line.Trim().StartsWith("https://github.com/") && line.Contains("/issues/"))
                                        {
                                            var issueUrl = line.Trim();
                                            _logger.LogInformation("Successfully created GitHub issue: {IssueUrl}", issueUrl);
                                            return issueUrl;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                
                _logger.LogInformation("GitHub issue created, response: {Response}", responseContent);
                return $"https://github.com/{_targetRepository}/issues";
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Failed to create GitHub issue. Status: {StatusCode}, Response: {Response}", 
                response.StatusCode, errorContent);
            throw new InvalidOperationException($"Failed to create GitHub issue: {response.StatusCode} - {errorContent}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating GitHub issue: {Title}", title);
            throw;
        }
    }

    public async Task<string> ListIssuesAsync(string state = "open", int maxCount = 10, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Listing GitHub issues: State={State}, MaxCount={MaxCount}, Repository={Repository}", 
                state, maxCount, _targetRepository);

            if (!await EnsureSessionAsync(cancellationToken))
            {
                throw new InvalidOperationException("GitHub MCP not configured or session could not be established");
            }

            var repoParts = _targetRepository!.Split('/');
            if (repoParts.Length != 2)
            {
                throw new InvalidOperationException($"Invalid repository format: {_targetRepository}. Expected 'owner/repo'");
            }

            var toolCallRequest = new
            {
                jsonrpc = "2.0",
                id = 4,
                method = "tools/call",
                @params = new
                {
                    name = "list_issues",
                    arguments = new
                    {
                        owner = repoParts[0],
                        repo = repoParts[1],
                        state = state.ToUpper(),
                        perPage = Math.Min(maxCount, 100)
                    }
                }
            };

            var requestContent = JsonSerializer.Serialize(toolCallRequest);
            _logger.LogInformation("Sending list_issues MCP request: {Request}", requestContent);
            var httpContent = new StringContent(requestContent, System.Text.Encoding.UTF8, "application/json");
            
            if (!string.IsNullOrEmpty(_sessionId))
            {
                httpContent.Headers.Add("mcp-session-id", _sessionId);
            }

            var response = await _httpClient.PostAsync(_mcpServerUrl, httpContent, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("GitHub list_issues response: {Response}", responseContent);
                
                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);
                if (result.TryGetProperty("result", out var resultElement))
                {
                    return resultElement.ToString();
                }

                return responseContent;
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Failed to list GitHub issues. Status: {StatusCode}, Response: {Response}", 
                response.StatusCode, errorContent);
            throw new InvalidOperationException($"Failed to list GitHub issues: {response.StatusCode} - {errorContent}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing GitHub issues");
            throw;
        }
    }

    public async Task<string> GetAvailableMcpToolsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving available MCP tools from GitHub server");

            if (!await EnsureSessionAsync(cancellationToken))
            {
                throw new InvalidOperationException("GitHub MCP not configured or session could not be established");
            }

            var request = new
            {
                jsonrpc = "2.0",
                id = 3,
                method = "tools/list",
                @params = new { }
            };

            var requestContent = JsonSerializer.Serialize(request);
            var httpContent = new StringContent(requestContent, System.Text.Encoding.UTF8, "application/json");
            
            if (!string.IsNullOrEmpty(_sessionId))
            {
                httpContent.Headers.Add("mcp-session-id", _sessionId);
            }

            var response = await _httpClient.PostAsync(_mcpServerUrl, httpContent, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("Available MCP tools: {Response}", responseContent);
                return responseContent;
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Failed to retrieve MCP tools. Status: {StatusCode}, Response: {Response}", 
                response.StatusCode, errorContent);
            throw new InvalidOperationException($"Failed to retrieve MCP tools: {response.StatusCode} - {errorContent}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving MCP tools");
            throw;
        }
    }

    public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Testing GitHub MCP server connection");
            if (!await EnsureSessionAsync(cancellationToken)) return false;
            var toolsJson = await GetAvailableMcpToolsAsync(cancellationToken);
            return !string.IsNullOrEmpty(toolsJson);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing GitHub MCP server connection");
            return false;
        }
    }

    public Task<IEnumerable<AIFunction>> GetAvailableToolsAsync(CancellationToken cancellationToken = default)
    {
        // In this implementation we simply return an empty set; function invocation
        // can be wired by the host application using McpChatTools.
        return Task.FromResult<IEnumerable<AIFunction>>([]);
    }

    public string? GetTargetRepository() => _targetRepository;
}
