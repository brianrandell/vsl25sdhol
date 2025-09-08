# AChatSA - Azure AI Chat with Smart Automation

**AChatSA** (Azure Chat with Smart Automation) is a cloud-based .NET 9 Aspire application that provides AI-powered chat with document question-answering capabilities using Azure services.

## Features

- **Azure OpenAI Integration** - Enterprise-grade AI models
- **Document Processing** with Azure AI Search for vector storage
- **Web-based Interface** with cloud-scale capabilities
- **Automatic Azure Provisioning** using Azure Developer CLI
- **Enterprise-ready** cloud architecture
- **Scalable** - Leverages Azure Container Apps for auto-scaling
- **Secure** - Built-in Azure security and compliance
- **GitHub MCP Integration** - Create and manage GitHub issues from natural language requests

## Architecture

The solution uses the .NET Aspire AppHost pattern with the following components:

- **AChatSA.AppHost** - Orchestration and Azure provisioning (main entry point)
- **AChatSA.Web** - Web application with chat interface
- **AChatSA.AI** - AI service layer with Azure OpenAI integration
- **AChatSA.DataIngestion** - Document processing with Azure AI Search
- **AChatSA.ServiceDefaults** - Shared configuration and telemetry
- **Test Projects** - Unit tests for AI and data ingestion components

## Prerequisites

### Required Software

1. **Git** - [Download](https://git-scm.com/downloads)
2. **.NET SDK 9.x** - [Download](https://dotnet.microsoft.com/download)
3. **Docker Desktop** - [Download](https://www.docker.com/products/docker-desktop/)
   - Configure with ≥ 4 CPUs and 8-16 GB RAM
4. **Azure Developer CLI (azd)** - [Download](https://learn.microsoft.com/azure/developer/azure-developer-cli/install-azd)
5. **Azure CLI** - [Download](https://learn.microsoft.com/cli/azure/install-azure-cli)

### Azure Requirements

- Active Azure subscription with permissions to create resources
- Azure OpenAI service access (may require approval)
- Sufficient quota for Azure Container Apps and AI services

### Verify Prerequisites

```bash
# Check required tools
git --version
dotnet --info
docker run hello-world

# Azure tools
azd version
az --version

# Login to Azure
azd auth login
az login
```

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd vsl25sdholdev/solutions/cloud
```

### 2. Trust HTTPS Certificate (First-time only)

```bash
dotnet dev-certs https --trust
```

### 3. Configure Azure

You have two options for Azure configuration:

#### Option A: Using Azure Developer CLI (Recommended)

```bash
cd AChatSA

# Initialize azd for the project
azd init

# Provision Azure resources and deploy
azd up
```

The `azd up` command will:

- Create all required Azure resources
- Configure the application with connection strings
- Deploy the application to Azure Container Apps

#### Option B: Manual Configuration with User Secrets

For local development without automatic provisioning:

##### Using Visual Studio

1. Right-click on AChatSA.AppHost project → "Manage User Secrets"
2. Add the following configuration:

   ```json
   {
     "Azure": {
       "SubscriptionId": "<Your subscription id>",
       "AllowResourceGroupCreation": true,
       "ResourceGroup": "<Valid resource group name>",
       "Location": "<Valid Azure location>"
     }
   }
   ```

##### Using Command Line

```bash
cd AChatSA/AChatSA.AppHost
dotnet user-secrets init
dotnet user-secrets set "Azure:SubscriptionId" "YOUR-SUBSCRIPTION-ID"
dotnet user-secrets set "Azure:AllowResourceGroupCreation" "true"
dotnet user-secrets set "Azure:ResourceGroup" "YOUR-RESOURCE-GROUP-NAME"
dotnet user-secrets set "Azure:Location" "YOUR-AZURE-LOCATION"
```

### 4. Build and Run

#### Using Visual Studio 2022

1. Open `AChatSA.sln` in Visual Studio
2. Set **AChatSA.AppHost** as startup project
3. Press **Ctrl+F5** or click **Start** button
4. Application will open in your default browser

#### Using Visual Studio Code

1. Open the folder in VS Code
2. Install required extensions:
   - C# Dev Kit (ms-dotnettools.csdevkit)
   - C# (ms-dotnettools.csharp)
   - .NET Install Tool (ms-dotnettools.vscode-dotnet-runtime)
3. Run the application:

   ```bash
   dotnet run --project AChatSA/AChatSA.AppHost/AChatSA.AppHost.csproj
   ```

#### Using Command Line

```bash
# Restore packages
dotnet restore AChatSA.sln

# Build solution
dotnet build AChatSA.sln

# Run the application
dotnet run --project AChatSA/AChatSA.AppHost/AChatSA.AppHost.csproj
```

### 5. Access the Application

- **Local Development**: `https://localhost:7xxx` (port varies)
- **Azure Deployment**: URL provided by azd after deployment
- **Aspire Dashboard**: `https://localhost:17xxx` (for monitoring)

## Usage

1. **Chat Interface** - Ask questions directly to Azure OpenAI models
2. **Document Upload** - Upload PDFs or text files for analysis
3. **Vector Search** - Documents are indexed in Azure AI Search
4. **Context-aware Responses** - AI uses uploaded documents to answer questions
5. **Scalable Processing** - Handles multiple users and documents concurrently

## Development Commands

```bash
# Build specific projects
dotnet build AChatSA/AChatSA.Web/AChatSA.Web.csproj
dotnet build AChatSA/AChatSA.AI/AChatSA.AI.csproj

# Run tests
dotnet test AChatSA.sln

# Format code
dotnet format AChatSA.sln

# Clean build artifacts
dotnet clean AChatSA.sln

# Azure Developer CLI commands
azd up          # Provision and deploy everything
azd deploy      # Deploy code changes only
azd down        # Delete all Azure resources
azd monitor     # View application logs and metrics
```

## Configuration

### Application Settings

The application uses Azure App Configuration and Key Vault for secure settings management.

### Environment Variables

When deployed to Azure, the following are configured automatically:

- Azure OpenAI endpoint and keys
- Azure AI Search connection strings
- Application Insights instrumentation key

### GitHub MCP Server Configuration

AChatSA includes support for the GitHub Model Context Protocol (MCP) server, enabling natural language creation of GitHub issues. To configure:

1. **Create a GitHub Fine-Grained Personal Access Token**:
   - Go to GitHub Settings → Developer settings → Personal access tokens → Fine-grained tokens
   - Create a token with: Issues (Read/Write) and Metadata (Read) permissions
   - Scope it to your target repository

2. **Configure for Local Development**:

   ```bash
   cd AChatSA/AChatSA.Web
   dotnet user-secrets init
   dotnet user-secrets set "GitHub:PersonalAccessToken" "github_pat_11AAA..."
   dotnet user-secrets set "GitHub:TargetRepository" "owner/repo-name"
   dotnet user-secrets set "Entra:TenantId" "<your-tenant-guid>"
   ```

3. **Configure for Azure Deployment**:

   ```bash
   # Using Azure CLI to set App Service settings
   az webapp config appsettings set --name <app-name> --resource-group <rg-name> \
     --settings GitHub__PersonalAccessToken="github_pat_11AAA..." \
                GitHub__TargetRepository="owner/repo-name"
   ```

4. **Requirements**:
   - GitHub Copilot subscription (for MCP server access)
   - Target repository must exist and have issues enabled

For detailed setup instructions, see [GITHUB_MCP_SETUP.md](./GITHUB_MCP_SETUP.md)

## Technology Stack

- **.NET 9.0** with C# 13
- **.NET Aspire** for orchestration
- **ASP.NET Core** web framework
- **Azure OpenAI** service for LLM
- **Azure AI Search** for vector storage and retrieval
- **Azure Container Apps** for hosting
- **Azure.AI.OpenAI** - Azure OpenAI client library
- **Aspire.Azure.AI.OpenAI** - Aspire integration
- **Microsoft.Extensions.AI** - Unified AI abstractions
- **Semantic Kernel** - AI orchestration framework

## Troubleshooting

### Azure Developer CLI Issues

```bash
# Ensure you're logged in to Azure
azd auth login
az login

# Check Azure subscription is set correctly
az account show

# If provisioning fails, try cleaning up and retrying
azd down --force
azd up
```

### Azure Resource Issues

```bash
# Check resource group exists
az group show --name YOUR-RESOURCE-GROUP

# List resources in the group
az resource list --resource-group YOUR-RESOURCE-GROUP

# Check deployment status
azd status
```

### Connection Issues

- Verify Azure OpenAI service is provisioned and accessible
- Check firewall rules allow access from your IP
- Ensure API keys are correctly configured

### Build Issues

```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Clean and rebuild
dotnet clean AChatSA.sln
dotnet restore AChatSA.sln
dotnet build AChatSA.sln
```

## Cost Management

### Estimated Costs

- **Azure OpenAI**: Pay per token (varies by model)
- **Azure AI Search**: Based on tier and usage
- **Azure Container Apps**: Pay for compute resources used
- **Storage**: Minimal costs for document storage

### Cost Optimization Tips

1. Use Azure Cost Management to monitor spending
2. Set up budget alerts
3. Consider using smaller models for development
4. Delete unused resources with `azd down`
5. Use auto-scaling policies to optimize compute costs

## Security Considerations

- All secrets stored in Azure Key Vault
- Network isolation with private endpoints (optional)
- Built-in Azure security center monitoring
- Compliance with Azure security best practices
- Regular security updates via Azure platform

## Additional Resources

- [Azure Developer CLI Documentation](https://learn.microsoft.com/azure/developer/azure-developer-cli/)
- [Azure OpenAI Documentation](https://learn.microsoft.com/azure/ai-services/openai/)
- [Azure AI Search Documentation](https://learn.microsoft.com/azure/search/)
- [.NET Aspire Azure Integration](https://learn.microsoft.com/dotnet/aspire/azure/)
- [Azure Container Apps Documentation](https://learn.microsoft.com/azure/container-apps/)

---

*Last Updated: January 2025*
