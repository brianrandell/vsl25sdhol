# GitHub MCP Server Configuration Guide

This guide provides step-by-step instructions for configuring OChatQALO to use the GitHub MCP (Model Context Protocol) server for creating GitHub issues from natural language feature requests.

## Prerequisites

1. **GitHub Account**: You need a GitHub account with access to a repository where issues will be created
2. **Target Repository**: The repository must already exist (created out-of-band, not by the application)
3. **GitHub Copilot Subscription**: Required for access to the GitHub MCP server at `https://api.githubcopilot.com/mcp/`
4. **OChatQALO Application**: This guide assumes you have OChatQALO running locally

## Step 1: Create GitHub Fine-Grained Personal Access Token

### 1.1 Navigate to GitHub Token Settings
1. Go to [GitHub](https://github.com) and sign in
2. Click your profile picture → **Settings**
3. Scroll down and click **Developer settings** (left sidebar)
4. Click **Personal access tokens** → **Fine-grained tokens**

### 1.2 Generate New Fine-Grained Token
1. Click **Generate new token**
2. Fill out the token creation form:
   - **Token name**: `OChatQALO MCP Integration`
   - **Expiration**: Choose appropriate timeframe (90 days recommended for development)
   - **Resource owner**: Select your username or organization
   - **Repository access**: Choose one of:
     - **Selected repositories**: Choose only the repository where you want to create issues
     - **All repositories**: If you want broader access (less secure)

### 1.3 Configure Repository Permissions
Under **Repository permissions**, grant the following:
- ✅ **Issues**: Read and Write (to create and manage issues)
- ✅ **Metadata**: Read (to access repository information)
- ✅ **Pull requests**: Read (if you want to create PRs later - optional)

**Note**: Fine-grained tokens provide much more granular control than classic tokens. You only grant the minimum permissions needed for your specific repository.

### 1.4 Save Your Token
1. Click **Generate token**
2. **IMPORTANT**: Copy the token immediately - it will not be shown again
3. Store it securely (you'll use it in the next step)

**Example fine-grained token format**: `github_pat_11AAAAAAAAA0_1234567890abcdef...` (much longer than classic tokens)

### 1.5 Why Fine-Grained Tokens are Better
- **More secure**: Repository-specific permissions instead of account-wide access
- **Better audit trail**: Clear visibility into what each token can access
- **Principle of least privilege**: Only grant the exact permissions needed
- **Organization friendly**: Easier for organizations to manage and monitor
- **Future-proof**: GitHub's recommended approach going forward

## Step 2: Configure Application Settings

### 2.1 Development Configuration (User Secrets)

For local development, use .NET User Secrets to store sensitive information:

```bash
# Navigate to the OChatQALO.Web project directory
cd /path/to/srcenh/local/OChatQALO/OChatQALO.Web

# Set GitHub Personal Access Token (fine-grained)
dotnet user-secrets set "GitHub:PersonalAccessToken" "github_pat_11AAAAAAAAA0_your_token_here"

# Set target repository (format: owner/repo-name)
dotnet user-secrets set "GitHub:TargetRepository" "your-username/your-repo-name"

# Verify secrets are set correctly
dotnet user-secrets list
```

**Expected output:**
```
GitHub:PersonalAccessToken = github_pat_11AAAAAAAAA0_your_token_here
GitHub:TargetRepository = your-username/your-repo-name
```

### 2.2 Repository Format Examples

- Personal repository: `johndoe/my-feature-requests`
- Organization repository: `mycompany/product-feedback`  
- Public repository: `opensource-org/community-requests`

## Step 3: Verify Configuration

### 3.1 Test MCP Server Connection
```bash
# Test connection to GitHub MCP server
curl -I https://api.githubcopilot.com/mcp/_ping

# Expected response
HTTP/1.1 200 OK
```

### 3.2 Verify Repository Access
1. Navigate to your target repository on GitHub
2. Confirm you can manually create an issue (this validates write permissions)
3. Check that the repository name in your configuration matches exactly

### 3.3 Test Token Permissions
You can test your token permissions using curl (recommended) or GitHub CLI:

```bash
# Test with curl (fine-grained token) - RECOMMENDED
curl -H "Authorization: token github_pat_11AAAAAAAAA0_your_token_here" \
  https://api.github.com/repos/your-username/your-repo-name

# Test issue creation permission specifically
curl -H "Authorization: token github_pat_11AAAAAAAAA0_your_token_here" \
  https://api.github.com/repos/your-username/your-repo-name/issues

# GitHub CLI testing (may not work with fine-grained tokens)
# Note: GitHub CLI may require additional permissions for fine-grained tokens
export GITHUB_TOKEN="github_pat_11AAAAAAAAA0_your_token_here"
gh repo view your-username/your-repo-name
# If this fails with "HTTP 403: Resource not accessible by personal access token"
# it's likely due to GitHub CLI requiring broader permissions than our MCP app needs
```

**Expected curl responses:**
- **Success (200 OK)**: Repository information returned as JSON
- **Success for issues (200 OK)**: List of issues returned (may be empty array)
- **Failure (404)**: Repository not found or token lacks access
- **Failure (403)**: Token exists but lacks required permissions

## Step 4: Production Configuration

### 4.1 Environment Variables (Recommended for Production)

```bash
# Set in your deployment environment
export GitHub__PersonalAccessToken="github_pat_11AAAAAAAAA0_your_production_token"
export GitHub__TargetRepository="org/production-repo"
export GitHub__McpServerUrl="https://api.githubcopilot.com/mcp/"
```

### 4.2 Azure App Service Configuration

```bash
# Using Azure CLI
az webapp config appsettings set \
  --resource-group myResourceGroup \
  --name myAppName \
  --settings \
    "GitHub:PersonalAccessToken=github_pat_11AAAAAAAAA0_your_production_token" \
    "GitHub:TargetRepository=org/production-repo"
```

### 4.3 Docker Environment

```yaml
# docker-compose.yml
services:
  ochatqalo:
    environment:
      - GitHub__PersonalAccessToken=github_pat_11AAAAAAAAA0_your_token
      - GitHub__TargetRepository=org/repo-name
      - GitHub__McpServerUrl=https://api.githubcopilot.com/mcp/
```

## Step 5: Using the Feature Request System

### 5.1 Access the Feature Request Page
1. Start OChatQALO application
2. Navigate to the chat interface
3. Click **Feature Request** button in the header
4. Or directly visit: `http://localhost:5000/feature-request`

### 5.2 Create a Feature Request
1. Enter your feature request in natural language
2. Click **Process Request** (or Ctrl+Enter)
3. Review the generated GitHub issue preview
4. Click **Create GitHub Issue** to submit

### 5.3 Example Feature Requests

**Good examples:**
- "Add a dark mode toggle to the application settings so users can switch between light and dark themes"
- "I want to export chat conversations to PDF format for offline reading and sharing"
- "Add keyboard shortcuts for common actions like creating new chats and submitting messages"

**Less effective examples:**
- "Make it better" (too vague)
- "Fix the bug" (no description of the issue)

## Troubleshooting

### Common Issues and Solutions

#### 1. "Unauthorized" Errors
**Symptoms**: HTTP 401 errors when creating issues

**Solutions**:
- Verify fine-grained PAT has correct permissions (Issues: Read and Write, Metadata: Read)
- Check if token has expired and generate a new one
- Confirm token is set correctly in user secrets: `dotnet user-secrets list`
- Ensure the token is scoped to the correct repository

#### 2. "Repository not found" Errors
**Symptoms**: HTTP 404 errors or "repository not accessible"

**Solutions**:
- Verify repository name format: `owner/repo-name` (case-sensitive)
- Check that the repository exists and is accessible
- Confirm your fine-grained token is scoped to include this specific repository
- Ensure the repository is included in your token's repository access list

#### 2.5. GitHub CLI "HTTP 403: Resource not accessible by personal access token"
**Symptoms**: `gh repo view` or other GitHub CLI commands fail with 403 error, but curl works fine

**Solutions**:
- This is expected behavior - GitHub CLI requires broader permissions than our MCP application
- Fine-grained tokens work perfectly for the MCP feature request functionality
- Use curl testing instead: `curl -H "Authorization: token YOUR_TOKEN" https://api.github.com/repos/owner/repo`
- If you need GitHub CLI to work, consider creating a separate classic token with broader scope for CLI use only
- **Important**: The MCP application will work fine even if GitHub CLI testing fails

#### 3. MCP Server Connection Issues
**Symptoms**: Connection timeouts or "server not responding"

**Solutions**:
- Verify GitHub Copilot subscription is active
- Test MCP server endpoint: `curl https://api.githubcopilot.com/mcp/_ping`
- Check network connectivity and firewall settings
- Ensure you're not behind a corporate proxy blocking the connection

#### 4. Configuration Not Loading
**Symptoms**: Application errors about missing configuration

**Solutions**:
- Verify user secrets are set: `dotnet user-secrets list`
- Check appsettings.json has the GitHub section
- Confirm environment variable names match exactly (case-sensitive)
- For production, verify environment variables are properly set

#### 5. Natural Language Processing Issues
**Symptoms**: Invalid or poorly structured issue generation

**Solutions**:
- Ensure Ollama is running and accessible
- Verify the chat model (llama3.2) is available
- Try more descriptive and specific feature requests
- Check application logs for AI service errors

### Configuration Validation

The application validates configuration on startup. Check the logs for:

- ✅ GitHub MCP server connection successful
- ✅ Repository access validated  
- ✅ Token permissions confirmed
- ❌ Configuration errors with specific guidance

### Getting Help

If you encounter issues not covered in this guide:

1. Check the application logs for detailed error messages
2. Verify all prerequisites are met
3. Test each component individually (token, repository access, MCP server)
4. Ensure the target repository allows issue creation

## Security Best Practices

### Token Management
- Use minimal required permissions (Issues: Read and Write, Metadata: Read)
- Scope tokens to specific repositories only (never "All repositories" unless necessary)
- Store tokens securely (User Secrets for dev, env vars for production)
- Rotate tokens regularly (every 90 days recommended)
- Never commit tokens to source control
- Use separate tokens for different environments and repositories

### Repository Security  
- Create a dedicated repository for feature requests if needed
- Use appropriate repository visibility (private/public)
- Consider using GitHub issue templates for consistency
- Monitor issue creation for abuse or spam

### Network Security
- Ensure secure connections (HTTPS) to GitHub MCP server
- Consider IP whitelisting if using in corporate environments
- Monitor network traffic for unusual patterns

## Configuration Reference

### Complete appsettings.json Example

```json
{
  "GitHub": {
    "McpServerUrl": "https://api.githubcopilot.com/mcp/",
    "TargetRepository": "username/repo-name",
    "PersonalAccessToken": ""
  }
}
```

### Environment Variables Reference

| Variable | Description | Example |
|----------|-------------|---------|
| `GitHub__PersonalAccessToken` | Fine-grained GitHub PAT with repo access | `github_pat_11AAAAAA...` |
| `GitHub__TargetRepository` | Target repo in owner/name format | `myorg/feedback` |
| `GitHub__McpServerUrl` | GitHub MCP server endpoint | `https://api.githubcopilot.com/mcp/` |

### Required GitHub Token Permissions (Fine-Grained)

| Permission | Access Level | Purpose | Required |
|------------|-------------|---------|----------|
| **Issues** | Read and Write | Create and manage issues | ✅ |
| **Metadata** | Read | Repository information access | ✅ |
| **Pull requests** | Read | Future PR creation capability | Optional |

**Repository Access**: Select specific repositories only (recommended) or all repositories (less secure)

---

**Need more help?** Check the application logs or create an issue in the OChatQALO repository with your configuration details (without sensitive tokens).