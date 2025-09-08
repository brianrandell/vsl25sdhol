using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace OChatQALO.AI.Services;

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

        if (string.IsNullOrEmpty(_targetRepository))
        {
            throw new InvalidOperationException("GitHub:TargetRepository configuration is required");
        }

        if (string.IsNullOrEmpty(_personalAccessToken))
        {
            throw new InvalidOperationException("GitHub:PersonalAccessToken configuration is required");
        }

        ConfigureHttpClient();
    }

    private void ConfigureHttpClient()
    {
        _httpClient.DefaultRequestHeaders.Clear();
        if (!string.IsNullOrEmpty(_personalAccessToken))
        {
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_personalAccessToken}");
        }
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "OChatQALO-MCP-Client/1.0");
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
                        name = "OChatQALO-MCP-Client",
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
                
                // Check for session ID in response headers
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

            // Parse repository owner and name
            var repoParts = _targetRepository!.Split('/');
            if (repoParts.Length != 2)
            {
                throw new InvalidOperationException($"Invalid repository format: {_targetRepository}. Expected 'owner/repo'");
            }

            // Create MCP JSON-RPC request for create_issue tool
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
            
            // Add session ID header if available
            if (!string.IsNullOrEmpty(_sessionId))
            {
                httpContent.Headers.Add("mcp-session-id", _sessionId);
            }

            var response = await _httpClient.PostAsync(_mcpServerUrl, httpContent, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);
                
                // Parse MCP response format
                if (result.TryGetProperty("result", out var resultElement))
                {
                    if (resultElement.TryGetProperty("content", out var contentArray) &&
                        contentArray.ValueKind == JsonValueKind.Array)
                    {
                        // Look for the issue URL in the response content
                        foreach (var content in contentArray.EnumerateArray())
                        {
                            if (content.TryGetProperty("text", out var textElement))
                            {
                                var text = textElement.GetString() ?? "";
                                // Try to extract issue URL from the response text
                                if (text.Contains("https://github.com/") && text.Contains("/issues/"))
                                {
                                    // Simple URL extraction - could be improved with regex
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
                return $"https://github.com/{_targetRepository}/issues"; // Fallback URL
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

            // Ensure MCP session is established
            if (!await EnsureSessionAsync(cancellationToken))
            {
                throw new InvalidOperationException("Failed to establish MCP session");
            }

            var repoParts = _targetRepository!.Split('/');
            if (repoParts.Length != 2)
            {
                throw new InvalidOperationException($"Invalid repository format: {_targetRepository}. Expected 'owner/repo'");
            }

            // Create MCP JSON-RPC request for list_issues tool with cursor-based pagination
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
                        state = state.ToUpper(), // GitHub expects uppercase state values
                        perPage = Math.Min(maxCount, 100) // Use perPage instead of per_page, and remove page parameter
                    }
                }
            };

            var requestContent = JsonSerializer.Serialize(toolCallRequest);
            _logger.LogInformation("Sending list_issues MCP request: {Request}", requestContent);
            var httpContent = new StringContent(requestContent, System.Text.Encoding.UTF8, "application/json");
            
            // Add session ID header if available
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
                
                // Check if this is an error response from the MCP server
                if (result.TryGetProperty("result", out var resultElement))
                {
                    if (resultElement.TryGetProperty("isError", out var isErrorElement) && 
                        isErrorElement.GetBoolean())
                    {
                        // This is an error response, extract the error message
                        if (resultElement.TryGetProperty("content", out var errorContentArray) &&
                            errorContentArray.ValueKind == JsonValueKind.Array)
                        {
                            var errorMessages = new List<string>();
                            foreach (var content in errorContentArray.EnumerateArray())
                            {
                                if (content.TryGetProperty("text", out var textElement))
                                {
                                    var text = textElement.GetString() ?? "";
                                    errorMessages.Add(text);
                                }
                            }
                            var errorMessage = string.Join(" ", errorMessages);
                            _logger.LogError("MCP server returned error for list_issues: {ErrorMessage}", errorMessage);
                            return $"❌ GitHub MCP server error: {errorMessage}";
                        }
                    }
                    
                    // Parse successful MCP response format
                    if (resultElement.TryGetProperty("content", out var contentArray) &&
                        contentArray.ValueKind == JsonValueKind.Array)
                    {
                        // Extract issue information from the response content
                        var issuesList = new List<string>();
                        
                        foreach (var content in contentArray.EnumerateArray())
                        {
                            if (content.TryGetProperty("text", out var textElement))
                            {
                                var text = textElement.GetString() ?? "";
                                if (!string.IsNullOrEmpty(text))
                                {
                                    // Parse the JSON response to extract issue details
                                    try
                                    {
                                        var issuesData = JsonSerializer.Deserialize<JsonElement>(text);
                                        if (issuesData.TryGetProperty("issues", out var issuesArray))
                                        {
                                            var tableRows = new List<string>();
                                            tableRows.Add(""); // Empty line before table
                                            tableRows.Add("| Issue # | Title | Status |");
                                            tableRows.Add("|---------|-------|--------|");
                                            
                                            foreach (var issue in issuesArray.EnumerateArray())
                                            {
                                                var number = issue.TryGetProperty("number", out var numProp) ? numProp.GetInt32() : 0;
                                                var title = issue.TryGetProperty("title", out var titleProp) ? titleProp.GetString() ?? "undefined" : "undefined";
                                                var status = issue.TryGetProperty("state", out var stateProp) ? stateProp.GetString() ?? "UNKNOWN" : "UNKNOWN";
                                                
                                                // Debug logging to see what we're getting
                                                _logger.LogInformation("Processing issue #{Number}: Title='{Title}', Status='{Status}'", number, title, status);
                                                
                                                // Validate we have a valid repository format
                                                if (string.IsNullOrEmpty(_targetRepository) || !_targetRepository.Contains('/'))
                                                {
                                                    _logger.LogError("Invalid target repository format: {Repository}", _targetRepository ?? "null");
                                                    continue;
                                                }
                                                
                                                // Create GitHub issue URL
                                                var repoPathParts = _targetRepository.Split('/');
                                                if (repoPathParts.Length < 2)
                                                {
                                                    _logger.LogError("Repository path does not contain owner/repo: {Repository}", _targetRepository);
                                                    continue;
                                                }
                                                
                                                var issueUrl = $"https://github.com/{repoPathParts[0]}/{repoPathParts[1]}/issues/{number}";
                                                _logger.LogInformation("Generated issue URL: {Url}", issueUrl);
                                                
                                                // Create markdown table row with hyperlinked title (avoiding emoji encoding issues)
                                                var linkedTitle = $"[{title} →]({issueUrl})";
                                                _logger.LogInformation("Generated linked title: {LinkedTitle}", linkedTitle);
                                                tableRows.Add($"| #{number} | {linkedTitle} | {status} |");
                                            }
                                            
                                            var formattedTable = string.Join("\n", tableRows);
                                            formattedTable += "\n\n*Click any issue title to open it in GitHub in a new tab.*";
                                            issuesList.Add(formattedTable);
                                        }
                                    }
                                    catch (JsonException)
                                    {
                                        // Fallback to original text if JSON parsing fails
                                        issuesList.Add(text);
                                    }
                                }
                            }
                        }
                        
                        if (issuesList.Count > 0)
                        {
                            var formattedResponse = string.Join("\n\n", issuesList);
                            _logger.LogInformation("Successfully retrieved {Count} GitHub issues", issuesList.Count);
                            return formattedResponse;
                        }
                        else
                        {
                            return $"No {state} issues found in repository {_targetRepository}.";
                        }
                    }
                }
                
                // Fallback: return raw response if we can't parse it
                return $"GitHub issues retrieved, but response format was unexpected:\n{responseContent}";
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Failed to list GitHub issues. Status: {StatusCode}, Response: {Response}", 
                response.StatusCode, errorContent);
            throw new InvalidOperationException($"Failed to list GitHub issues: {response.StatusCode} - {errorContent}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing GitHub issues: State={State}, MaxCount={MaxCount}", state, maxCount);
            throw;
        }
    }

    public async Task<string> GetAvailableMcpToolsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting available MCP tools from GitHub server");

            // Ensure MCP session is established
            if (!await EnsureSessionAsync(cancellationToken))
            {
                throw new InvalidOperationException("Failed to establish MCP session");
            }

            // Request tools list from MCP server
            var toolsListRequest = new
            {
                jsonrpc = "2.0",
                id = 5,
                method = "tools/list"
            };

            var requestContent = JsonSerializer.Serialize(toolsListRequest);
            var httpContent = new StringContent(requestContent, System.Text.Encoding.UTF8, "application/json");
            
            if (!string.IsNullOrEmpty(_sessionId))
            {
                httpContent.Headers.Add("mcp-session-id", _sessionId);
            }

            var response = await _httpClient.PostAsync(_mcpServerUrl, httpContent, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("MCP tools list response: {Response}", responseContent);
                
                var result = JsonSerializer.Deserialize<JsonElement>(responseContent);
                
                // Parse MCP response format for tools list
                if (result.TryGetProperty("result", out var resultElement))
                {
                    if (resultElement.TryGetProperty("tools", out var toolsArray) &&
                        toolsArray.ValueKind == JsonValueKind.Array)
                    {
                        var toolNames = new List<string>();
                        
                        foreach (var tool in toolsArray.EnumerateArray())
                        {
                            if (tool.TryGetProperty("name", out var nameElement))
                            {
                                var name = nameElement.GetString() ?? "";
                                if (!string.IsNullOrEmpty(name))
                                {
                                    toolNames.Add(name);
                                }
                            }
                        }
                        
                        if (toolNames.Count > 0)
                        {
                            var formattedResponse = $"Available GitHub MCP Tools:\n• {string.Join("\n• ", toolNames)}";
                            _logger.LogInformation("Retrieved {Count} available MCP tools", toolNames.Count);
                            return formattedResponse;
                        }
                        else
                        {
                            return "No tools found in the MCP tools list response.";
                        }
                    }
                }
                
                // Fallback: return raw response if we can't parse it
                return $"MCP tools list retrieved, but response format was unexpected:\n{responseContent}";
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Failed to get MCP tools list. Status: {StatusCode}, Response: {Response}", 
                response.StatusCode, errorContent);
            throw new InvalidOperationException($"Failed to get MCP tools list: {response.StatusCode} - {errorContent}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available MCP tools");
            throw;
        }
    }

    public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Testing connection to GitHub MCP server: {ServerUrl}", _mcpServerUrl);
            
            // Test MCP session initialization
            var sessionResult = await EnsureSessionAsync(cancellationToken);
            if (!sessionResult)
            {
                _logger.LogWarning("Failed to establish MCP session");
                return false;
            }
            
            // Test tools/list to verify MCP server is responding
            var toolsListRequest = new
            {
                jsonrpc = "2.0",
                id = 3,
                method = "tools/list"
            };

            var requestContent = JsonSerializer.Serialize(toolsListRequest);
            var httpContent = new StringContent(requestContent, System.Text.Encoding.UTF8, "application/json");
            
            if (!string.IsNullOrEmpty(_sessionId))
            {
                httpContent.Headers.Add("mcp-session-id", _sessionId);
            }

            var response = await _httpClient.PostAsync(_mcpServerUrl, httpContent, cancellationToken);
            var isSuccess = response.IsSuccessStatusCode;
            
            if (isSuccess)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("GitHub MCP server connection test successful. Available tools: {Response}", responseContent);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning("GitHub MCP server connection test failed. Status: {StatusCode}, Response: {Response}", 
                    response.StatusCode, errorContent);
            }
            
            return isSuccess;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing GitHub MCP server connection");
            return false;
        }
    }

    public Task<IEnumerable<AIFunction>> GetAvailableToolsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Providing available GitHub API functions");
            
            // Return a list of available GitHub API functions we support
            var aiFunctions = new List<AIFunction>
            {
                AIFunctionFactory.Create(
                    () => "Creates a GitHub issue",
                    "create_issue",
                    "Creates a new issue in the configured repository"
                ),
                AIFunctionFactory.Create(
                    () => "Lists GitHub issues",
                    "list_issues", 
                    "Lists issues from the configured repository with optional filtering"
                ),
                AIFunctionFactory.Create(
                    () => "Tests GitHub API connection",
                    "test_connection", 
                    "Tests connectivity and access to the configured repository"
                )
            };
            
            _logger.LogInformation("Providing {Count} GitHub API functions", aiFunctions.Count);
            return Task.FromResult<IEnumerable<AIFunction>>(aiFunctions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error providing GitHub API functions");
            return Task.FromResult(Enumerable.Empty<AIFunction>());
        }
    }

    public string? GetTargetRepository() => _targetRepository;
}
