# GitHub MCP Server Configuration (Cloud: AChatSA)

This guide explains how to connect the cloud app (AChatSA) to the GitHub MCP (Model Context Protocol) server so users can create and manage GitHub issues from the chat and the Feature Request page.

Key differences vs local:
- Uses Azure OpenAI + Azure AI Search (not Ollama/Qdrant).
- Same Feature Request flow and MCP tools, but runs with Azure credentials and cloud-friendly defaults.

## Prerequisites
- GitHub account with access to a target repository (issues enabled).
- GitHub Copilot subscription (for `https://api.githubcopilot.com/mcp/`).
- Fine‑grained Personal Access Token (PAT) with:
  - Repository permissions: Issues (Read/Write), Metadata (Read).
- For Azure-hosted environments: access to configure App Service/App Host App Settings.

## 1) Create a Fine‑Grained PAT
1. GitHub → Settings → Developer settings → Personal access tokens → Fine‑grained tokens → Generate new token.
2. Token name: “AChatSA MCP Integration”.
3. Repository access: the repo where issues will be created.
4. Repository permissions: Issues (Read/Write), Metadata (Read).
5. Generate and copy the token (only shown once).

Example format: `github_pat_11AAAAAAAAA0_...`

## 2) Local Development (User Secrets)
Project: `srcenh/cloud/AChatSA/AChatSA.Web`

Configure required secrets:

```
cd srcenh/cloud/AChatSA/AChatSA.Web

# GitHub MCP settings
dotnet user-secrets set "GitHub:PersonalAccessToken" "github_pat_11AAA..."
dotnet user-secrets set "GitHub:TargetRepository" "owner/repo-name"
# Optional (defaults to official endpoint)
dotnet user-secrets set "GitHub:McpServerUrl" "https://api.githubcopilot.com/mcp/"

# Entra tenant for DefaultAzureCredential selection (required)
dotnet user-secrets set "Entra:TenantId" "<your-tenant-guid>"

# Verify
dotnet user-secrets list
```

Notes:
- `Entra:TenantId` is required by `Program.cs` to ensure `DefaultAzureCredential` uses the correct tenant for Azure OpenAI and Azure Search.
- You can also set `AZURE_TENANT_ID` environment variable instead of `Entra:TenantId`.
- Data ingestion of PDFs from `wwwroot/Data` only runs in Development.

## 3) Running Locally
- Restore/build: `dotnet build srcenh/cloud/AChatSA.sln`
- Run: `dotnet run --project srcenh/cloud/AChatSA/AChatSA.AppHost/AChatSA.AppHost.csproj`
- Open the app, then:
  - Toggle “GitHub MCP” in the chat header to test connectivity.
  - Navigate to `/feature-request` to create a GitHub issue from natural language.

## 4) Azure App Service (or Cloud) Configuration
Set the following app settings (environment variables) on your Web app:

Required:
- `GitHub__PersonalAccessToken` = `github_pat_...`
- `GitHub__TargetRepository` = `owner/repo-name`
- `Entra__TenantId` = `<your-tenant-guid>`

Optional:
- `GitHub__McpServerUrl` = `https://api.githubcopilot.com/mcp/`

Example (Azure CLI):
```
az webapp config appsettings set \
  --resource-group <rg> \
  --name <app-name> \
  --settings \
    GitHub__PersonalAccessToken=github_pat_11AAA... \
    GitHub__TargetRepository=owner/repo-name \
    Entra__TenantId=<your-tenant-guid> \
    GitHub__McpServerUrl=https://api.githubcopilot.com/mcp/
```

## 5) Verifying Configuration
- MCP endpoint ping (optional): `curl -I https://api.githubcopilot.com/mcp/_ping` → `200 OK`.
- In the app:
  - Chat header → “GitHub MCP”: shows status (Connected/Connecting/Error/Disconnected).
  - `/feature-request`: process a request → preview → create GitHub issue → should open a link to the new issue.

## 6) Troubleshooting
- Unauthorized (401):
  - Check PAT scopes (Issues: Read/Write, Metadata: Read).
  - Ensure token is valid and correctly set in User Secrets or App Settings.
- Repository not found/404:
  - Confirm exact `owner/repo-name` and that PAT is scoped to that repo.
- MCP connection fails:
  - Verify Copilot subscription; test `_ping`; check firewall/proxy.
- Azure tenant errors:
  - Ensure `Entra__TenantId` (or `AZURE_TENANT_ID`) is set and valid.
- Poor NL processing:
  - Provide more specific requests; check logs; verify Azure OpenAI model configuration.

## 7) Usage Tips
- Feature Request UI lives at `/feature-request` and creates issues via the MCP server.
- Chat MCP toggle exposes extra tools (list issues, create issues from chat, etc.).
- In Development, telemetry is configured to allow sensitive data for easier debugging (see `Program.cs`).

If issues persist, review application logs and confirm all required settings are present in the running environment.

