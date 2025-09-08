# User Secrets Configuration in Applications

This document tracks the existing UserSecretsId configurations across all projects in the repository. These GUIDs are already configured in the project files, which means `dotnet user-secrets init` has already been run for each project.

## Cloud Track Projects

### GitHub Models Integration (GChatL)

**Project**: `src/cloud/GChatL/GChatL.csproj`  
**UserSecretsId**: `51e2d974-06f2-4ecb-b0f1-0ce80b219a28`

**Required Secrets**:
- `GitHubModels:Token` - GitHub Personal Access Token for GitHub Models API

**CLI Commands**:
```bash
cd src/cloud/GChatL
dotnet user-secrets set "GitHubModels:Token" "YOUR-GITHUB-PAT"
```

### Azure Chat Simple (AChatS)

**Project**: `src/cloud/AChatS/AChatS.csproj`  
**UserSecretsId**: `29bfde08-d89c-4ab5-9186-6a8054c927e1`

**Required Secrets**:
- `AzureOpenAI:Endpoint` - Azure OpenAI service endpoint
- `AzureAISearch:Endpoint` - Azure AI Search service endpoint

**CLI Commands**:
```bash
cd src/cloud/AChatS
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://your-name.openai.azure.com/"
dotnet user-secrets set "AzureAISearch:Endpoint" "https://your-search-service.search.windows.net"
```

### Azure Chat with Auto-provisioning (AChatSA)

#### AppHost Project
**Project**: `src/cloud/AChatSA/AChatSA.AppHost/AChatSA.AppHost.csproj`  
**UserSecretsId**: `f34909ce-dfcc-46b6-b00c-b0199c937a73`

**Required Secrets**:
- `Azure:SubscriptionId` - Azure subscription ID
- `Azure:AllowResourceGroupCreation` - Permission flag (true/false)
- `Azure:ResourceGroup` - Target resource group name
- `Azure:Location` - Azure region location

**CLI Commands**:
```bash
cd src/cloud/AChatSA/AChatSA.AppHost
dotnet user-secrets set "Azure:SubscriptionId" "YOUR-SUBSCRIPTION-ID"
dotnet user-secrets set "Azure:AllowResourceGroupCreation" "true"
dotnet user-secrets set "Azure:ResourceGroup" "YOUR-RESOURCE-GROUP-NAME"
dotnet user-secrets set "Azure:Location" "YOUR-AZURE-LOCATION"
```

#### Web Project
**Project**: `src/cloud/AChatSA/AChatSA.Web/AChatSA.Web.csproj`  
**UserSecretsId**: `00907b0c-8754-46f1-b117-0ae3f7ed83be`

**Note**: This web project has user secrets configured but may not require manual secret configuration as it uses auto-provisioning.

## Local Track Projects

### Ollama Chat Simple (OChatL)

**Project**: `src/local/OChatL/OChatL.csproj`  
**UserSecretsId**: `1bb2eea5-adb1-4a0f-8f1b-429372279324`

**Note**: Local Ollama projects typically don't require API keys or secrets as they use local AI models.

### Ollama Chat with Q&A (OChatQA)

#### AppHost Project
**Project**: `src/local/OChatQA/OChatQA.AppHost/OChatQA.AppHost.csproj`  
**UserSecretsId**: `51ef1eec-166c-4a73-ac34-52a64c12a00e`

**Note**: Orchestration project for local AI services. No secrets typically required.

#### Web Project
**Project**: `src/local/OChatQA/OChatQA.Web/OChatQA.Web.csproj`  
**UserSecretsId**: `3e4bd6bc-d5b7-44d5-816f-48900c832dce`

**Note**: Local web application using Ollama and Qdrant. No external API secrets required.

## Development Workflow

### For Workshop Attendees

Since all projects already have UserSecretsId configured:

1. **Visual Studio Users**: Use "Manage User Secrets" right-click option
2. **VS Code Users**: Use `dotnet user-secrets set` commands directly
3. **No need to run `dotnet user-secrets init`** - already done

### Secret Storage Locations

User secrets are stored in platform-specific locations:

- **Windows**: `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`
- **macOS**: `~/.microsoft/usersecrets/<UserSecretsId>/secrets.json`
- **Linux**: `~/.microsoft/usersecrets/<UserSecretsId>/secrets.json`

### Security Notes

- ✅ **Secrets are NOT stored in source control**
- ✅ **Each project has unique UserSecretsId**
- ✅ **Secrets are per-user, per-machine**
- ✅ **Production deployments should use Azure Key Vault or similar**

## Reference Documentation

- [Safe storage of app secrets in development in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-9.0&tabs=windows)
- [.NET Aspire Local Provisioning](https://learn.microsoft.com/dotnet/aspire/azure/local-provisioning#configuration)
- [GitHub Models Documentation](https://docs.github.com/github-models/prototyping-with-ai-models)

---

**Last Updated**: September 2025  
**Workshop**: VSLIVE! 2025 San Diego - Build a Copilot Agent Now with C# and Modern DevOps