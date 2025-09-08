# Exercise 9: MCP Integration Exploration

**Duration**: 30 minutes  
**Prerequisites**: Completed Exercise 7 or access to the reference solutions in `/solutions`

## Learning Objectives

By the end of this exercise, you will:

- Understand the Model Context Protocol (MCP) and its purpose
- Explore how MCP Client code integrates with AI chat applications
- Learn how to connect AI applications to GitHub as an MCP Server
- Understand the architecture of MCP tool invocation in chat workflows
- Discover how natural language requests become structured GitHub issues
- Recognize the benefits of protocol-based AI tool integration

## Overview

The Model Context Protocol (MCP) is an open protocol that enables seamless integration between AI applications and data sources. In this exercise, you'll explore how our solutions implement MCP client functionality to connect with GitHub as an MCP server, allowing users to create issues, list issues, and interact with repositories through natural language in the chat interface.

This capability goes beyond what the standard .NET AI templates provide - it's a custom enhancement that demonstrates how to extend AI applications with external tool integrations using industry-standard protocols.

## Background: What is MCP?

### The Model Context Protocol

MCP is an open protocol developed by Anthropic that standardizes how AI applications connect to data sources and tools. Think of it as a universal adapter that allows AI systems to interact with various services in a consistent way.

**Key Resources:**

- 📖 [MCP Specification](https://modelcontextprotocol.io/specification)
- 🛠️ [Microsoft C# MCP Toolkit](https://github.com/microsoft/model-context-protocol-sdk-dotnet)
- 📚 [MCP Documentation](https://modelcontextprotocol.io/docs)

### Why MCP Matters

1. **Standardization**: One protocol for all tool integrations
2. **Flexibility**: Switch between different MCP servers without code changes
3. **Security**: Built-in authentication and authorization patterns
4. **Extensibility**: Easy to add new tools and capabilities

## Part A: Exploring the Local Solution (OChatQALO)

### Step 1: Navigate to the Local Solution

```bash
# Navigate to the local solution
cd ~/vsl25sdholdev/solutions/local/OChatQALO

# Open in your preferred IDE
code .  # VS Code
# OR open OChatQALO.sln in Visual Studio
```

### Step 2: Understand the MCP Architecture

The MCP integration consists of several key components:

```text
OChatQALO.AI/
├── Services/
│   ├── IGitHubMcpService.cs      # MCP service interface
│   ├── GitHubMcpService.cs       # MCP client implementation
│   ├── McpChatTools.cs           # AI function wrappers
│   ├── IFeatureRequestService.cs # Natural language processing
│   └── FeatureRequestService.cs  # Feature request structuring
```

### Step 3: Examine the MCP Service Interface

Open `OChatQALO.AI/Services/IGitHubMcpService.cs`:

```csharp
public interface IGitHubMcpService
{
    Task<string> CreateIssueAsync(string title, string body, string[]? labels = null, CancellationToken cancellationToken = default);
    Task<string> ListIssuesAsync(string state = "open", int maxCount = 10, CancellationToken cancellationToken = default);
    Task<string> GetAvailableMcpToolsAsync(CancellationToken cancellationToken = default);
    Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<AIFunction>> GetAvailableToolsAsync(CancellationToken cancellationToken = default);
    string? GetTargetRepository();
}
```

**Key Observations:**

- Interface defines contract for GitHub operations
- Methods return strings for easy integration with chat
- Supports both querying and creation operations
- Includes diagnostic methods (TestConnection, GetAvailableTools)

### Step 4: Explore the MCP Client Implementation

Open `OChatQALO.AI/Services/GitHubMcpService.cs` and examine:

1. **Configuration Loading** (lines 27-39):

   ```csharp
   _mcpServerUrl = _configuration["GitHub:McpServerUrl"] ?? "https://api.githubcopilot.com/mcp/";
   _targetRepository = _configuration["GitHub:TargetRepository"];
   _personalAccessToken = _configuration["GitHub:PersonalAccessToken"];
   ```

2. **MCP Session Initialization** (lines 54-107):
   - Creates MCP session with protocol version
   - Establishes capabilities negotiation
   - Handles authentication

3. **Tool Invocation** (examine CreateIssueAsync method):
   - Constructs MCP-compliant JSON-RPC requests
   - Handles responses and error conditions
   - Returns user-friendly messages

### Step 5: Understand AI Function Integration

Open `OChatQALO.AI/Services/McpChatTools.cs`:

```csharp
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
```

**Key Pattern**: The `AIFunctionFactory.Create` method converts regular C# methods into AI-callable functions with:

- Automatic parameter extraction from natural language
- Type conversion and validation
- Description attributes for AI understanding

### Step 6: Trace the Integration in Chat.razor

Open `OChatQALO.Web/Components/Pages/Chat/Chat.razor`:

1. **Service Injection** (lines 8-11):

   ```razor
   @inject IGitHubMcpService GitHubMcpService
   @inject IFeatureRequestService FeatureRequestService
   @inject ILogger<McpChatTools> McpLogger
   ```

2. **Tool Registration** (in OnInitialized method):

   ```csharp
   // Create MCP chat tools if GitHub is configured
   mcpChatTools = McpChatTools.CreateMcpChatFunctions(
       FeatureRequestService, 
       GitHubMcpService, 
       McpLogger);
   
   // Combine search tools with MCP tools
   var allTools = new List<AIFunction> { AIFunctionFactory.Create(SearchAsync) };
   allTools.AddRange(mcpChatTools);
   chatOptions.Tools = allTools;
   ```

### Step 7: Configuration Requirements

Check `appsettings.json` or user secrets structure:

```json
{
  "GitHub": {
    "TargetRepository": "owner/repo-name",
    "PersonalAccessToken": "ghp_...",
    "McpServerUrl": "https://api.githubcopilot.com/mcp/" // Optional, has default
  }
}
```

## Part B: Exploring the Cloud Solution (AChatSA)

The cloud solution (`solutions/cloud/AChatSA`) has identical MCP integration with minor namespace differences:

1. **Navigate to cloud solution**:

   ```bash
   cd ~/vsl25sdholdev/solutions/cloud/AChatSA
   ```

2. **Compare service implementations**:
   - `AChatSA.AI/Services/GitHubMcpService.cs`
   - `AChatSA.AI/Services/McpChatTools.cs`
   - `AChatSA.Web/Components/Pages/Chat/Chat.razor`

3. **Note the consistency**: The MCP integration is identical, demonstrating protocol portability

## Part C: Understanding the Flow

### Natural Language to GitHub Issue Flow

```mermaid
graph TD
    A[User Types: "Create an issue to add dark mode"] --> B[Chat.razor]
    B --> C[AI Model with Tools]
    C --> D[McpChatTools.CreateGitHubIssueFromRequestAsync]
    D --> E[FeatureRequestService.ProcessNaturalLanguageRequestAsync]
    E --> F[Structure Request with AI]
    F --> G[GitHubMcpService.CreateIssueAsync]
    G --> H[MCP Protocol Request]
    H --> I[GitHub API]
    I --> J[Issue Created]
    J --> K[Response to User]
```

### Key Integration Points

1. **AI Function Discovery**: The AI model discovers available functions through metadata
2. **Natural Language Processing**: User intent is extracted and structured
3. **Protocol Translation**: Structured data becomes MCP-compliant requests
4. **Response Handling**: GitHub responses are formatted for chat display

## Part D: Testing the Integration

### Step 1: Configure GitHub Access

1. **Create a Personal Access Token**:
   - Go to GitHub Settings → Developer settings → Personal access tokens
   - Create a token with `repo` scope
   - Copy the token (starts with `ghp_`)

2. **Configure the application**:

   ```bash
   # For local development with .NET Secret Manager
   dotnet user-secrets set "GitHub:TargetRepository" "your-username/your-repo"
   dotnet user-secrets set "GitHub:PersonalAccessToken" "ghp_your_token_here"
   ```

### Step 2: Test MCP Functions

1. **Run the application**:

   ```bash
   dotnet run --project OChatQALO.AppHost
   ```

2. **Test commands in chat**:
   - "Test the GitHub connection"
   - "List open issues in the repository"
   - "Create an issue to add user authentication"
   - "What MCP tools are available?"

### Step 3: Verify GitHub Integration

1. Check your GitHub repository for created issues
2. Observe the structured format with title, body, and labels
3. Note how natural language became structured data

## Advanced Exploration

### Extending MCP Integration

Consider how you might extend the MCP integration:

1. **Add more GitHub operations**:
   - Close issues
   - Add comments
   - Create pull requests

2. **Integrate other MCP servers**:
   - Slack for notifications
   - Jira for project management
   - Confluence for documentation

3. **Implement MCP server**:
   - Expose your app's data via MCP
   - Allow other AI systems to query your application

### Protocol Details

Examine the MCP protocol structure:

```json
{
  "jsonrpc": "2.0",
  "id": 1,
  "method": "tools/call",
  "params": {
    "name": "create-issue",
    "arguments": {
      "title": "Add dark mode support",
      "body": "## Description\n\nImplement dark mode...",
      "labels": ["enhancement", "ui"]
    }
  }
}
```

## Troubleshooting

### MCP Connection Issues

**Problem**: "GitHub MCP is not configured"

- Verify GitHub:TargetRepository is set
- Ensure PersonalAccessToken has correct permissions
- Check token hasn't expired

**Problem**: "MCP initialization failed"

- Verify network connectivity
- Check MCP server URL is correct
- Review logs for detailed error messages

**Problem**: "Cannot create issues"

- Ensure PAT has `repo` scope
- Verify you have write access to target repository
- Check repository isn't archived

### Debugging Tips

1. **Enable detailed logging**:

   ```json
   {
     "Logging": {
       "LogLevel": {
         "OChatQALO.AI.Services": "Debug"
       }
     }
   }
   ```

2. **Use test methods**:
   - Call TestConnectionAsync first
   - Use GetAvailableMcpToolsAsync to verify tools

3. **Check the AI function registration**:
   - Set breakpoint in Chat.razor OnInitialized
   - Verify tools are added to chatOptions.Tools

## Key Takeaways

1. **MCP provides protocol-based tool integration** for AI applications
2. **Natural language becomes structured actions** through AI processing
3. **The integration is portable** between local and cloud deployments
4. **Security is handled** through proper authentication patterns
5. **The protocol is extensible** to support any MCP-compliant server
6. **AI functions bridge** the gap between chat and external tools

## Additional Resources

### MCP Resources

- 📖 [MCP Specification](https://modelcontextprotocol.io/specification)
- 🛠️ [C# MCP SDK](https://github.com/microsoft/model-context-protocol-sdk-dotnet)
- 📚 [MCP Server Registry](https://github.com/modelcontextprotocol/servers)
- 🎯 [Building MCP Servers](https://modelcontextprotocol.io/docs/server)

### Microsoft AI Resources

- 📖 [Microsoft.Extensions.AI Documentation](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai)
- 📖 [AI Functions in .NET](https://learn.microsoft.com/dotnet/ai/conceptual/ai-functions)
- 📖 [Semantic Kernel Integration](https://learn.microsoft.com/semantic-kernel/overview/)

### GitHub Integration

- 📖 [GitHub REST API](https://docs.github.com/rest)
- 📖 [GitHub Personal Access Tokens](https://docs.github.com/authentication/keeping-your-account-and-data-secure/creating-a-personal-access-token)
- 📖 [GitHub Apps vs OAuth Apps](https://docs.github.com/developers/apps/getting-started-with-apps/about-apps)

## Next Steps

Now that you understand MCP integration:

1. **Experiment with the integration** in your running application
2. **Create custom AI functions** for your specific needs
3. **Explore other MCP servers** in the [server registry](https://github.com/modelcontextprotocol/servers)
4. **Consider building an MCP server** for your own data sources
5. **Integrate MCP into your Exercise 7 application** if time permits

**Congratulations!** You've explored how Model Context Protocol enables powerful AI tool integrations, going beyond basic chat to create actionable workflows! 🎉
