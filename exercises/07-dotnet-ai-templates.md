# Exercise 7: .NET AI Templates

**Duration**: 45 minutes  
**Prerequisites**: Completed Exercises 1-6, GitHub repository with CI workflow

## Learning Objectives

By the end of this exercise, you will:

- Install and explore Microsoft's .NET AI templates
- Understand the evolution and capabilities of these templates
- Create an AI-powered chat application with your choice of deployment
- Configure either local (Ollama/Qdrant) or cloud (Azure OpenAI/Azure Search) AI services
- Enable .NET Aspire integration for orchestration
- Commit your AI application to GitHub and update your CI pipeline

## Overview

Microsoft's .NET AI templates represent a significant step forward in democratizing AI development for .NET developers. These templates provide a streamlined starting point for building AI-powered applications, handling common setup tasks and configurations while remaining flexible enough to support various deployment scenarios.

The templates leverage the `Microsoft.Extensions.AI` abstractions, allowing you to write code against interfaces rather than specific SDK implementations. This approach enables you to switch between different AI providers (local Ollama, Azure OpenAI, OpenAI, etc.) with minimal code changes.

## Background: The Evolution of .NET AI Templates

### The Journey from Preview 1 to Now

Microsoft's journey with .NET AI templates began with a vision to simplify AI development for .NET developers. Here's how the templates have evolved:

**Preview 1 (Initial Release)**

- Introduced basic chat application templates
- Focused on OpenAI and Azure OpenAI integration
- Provided foundational abstractions for AI services
- [Announcement Blog: .NET AI Template Preview 1](https://devblogs.microsoft.com/dotnet/announcing-dotnet-ai-template-preview1/)

**Preview 2 (Enhanced Capabilities)**

- Added vector store support for RAG (Retrieval-Augmented Generation)
- Introduced .NET Aspire integration for better orchestration
- Expanded provider support including Ollama for local AI
- Improved abstractions and dependency injection patterns
- [Announcement Blog: .NET AI Template Preview 2](https://devblogs.microsoft.com/dotnet/announcing-dotnet-ai-template-preview2/)

**Community Insights**

- The templates have been extensively analyzed by the community
- Developers appreciate the abstraction layer that prevents vendor lock-in
- The integration with .NET Aspire provides production-ready orchestration
- [Deep Dive: Exploring the new AI chat template](https://andrewlock.net/exploring-the-new-ai-chat-template/)

### Why These Templates Matter

1. **Abstraction Over Implementation**: Write once, deploy anywhere (local or cloud)
2. **Best Practices Built-In**: Proper dependency injection, configuration, and error handling
3. **RAG-Ready**: Built-in support for document ingestion and vector search
4. **Production-Ready**: Aspire integration provides health checks, telemetry, and orchestration

## Step-by-Step Instructions

### Step 1: Install the .NET AI Templates

1. **Open a terminal** and install the template package:

   ```bash
   dotnet new install Microsoft.Extensions.AI.Templates
   ```

2. **Verify installation** by listing available templates:

   ```bash
   dotnet new list ai
   ```

   You should see templates like:
   - `aichatweb` - AI Chat Web App
   - Additional AI-related templates

### Step 2: Navigate to Your Repository

1. **Open your terminal** and navigate to the repository you created in Exercise 1:

   ```bash
   # Navigate to your repository from Exercise 1
   # If you used the recommended name:
   cd ~/vsl25sdhol
   
   # Or if you chose a different name, use your repository name:
   cd ~/[your-repository-name]
   ```

   > **Important**: This should be the same repository you created in [Exercise 1: GitHub Repository Setup](./01-github-repository-setup.md) where you:
   > - Created a public GitHub repository (default name: `vsl25sdhol`)
   > - Added README.md, .gitignore, .gitattributes, and LICENSE files
   > - Created the initial folder structure with `src/` and `exercises/` directories

2. **Create a folder** for your AI application inside the existing `src/` directory:

   ```bash
   # You should already have a src/ directory from Exercise 1
   # Create a subfolder for your AI application
   mkdir -p src/AIChat
   cd src/AIChat
   ```

   This places your AI application within the repository structure you established in Exercise 1, maintaining a clean organization of all your lab work.

### Step 3: Choose Your Deployment Track

You have two options for creating your AI application. Choose based on your infrastructure preferences:

> **Visual Studio 2022 Users (Windows)**: You can alternatively use the GUI wizard instead of the command line:
> 1. Open Visual Studio 2022
> 2. File → New → Project
> 3. Search for "AI Chat Web App"
> 4. Configure your options through the wizard interface
> 5. Set the location to your repository's `src/AIChat` folder
> 
> The command-line instructions below work on all platforms.

#### Option A: Local Development Track (Ollama + Qdrant)

**For attendees who want to run everything locally:**

```bash
dotnet new aichatweb \
  --name LocalAIChat \
  --Framework net9.0 \
  --provider ollama \
  --vector-store qdrant \
  --use-aspire
```

**Requirements:**

- Ollama installed and running locally
- Docker Desktop for Qdrant container
- Models: `llama3.2` and `all-minilm` (pull with Ollama)

> **⚠️ Performance Note**: When using Aspire with Ollama, the default template configuration runs Ollama inside a Docker container, which:
> - Uses CPU-only inference (no GPU acceleration by default)
> - May result in slower response times compared to native Ollama
> - Requires additional Docker resources
> 
> **Alternative**: For better performance, you can reference the optimized solution in the `helpers/local/OChatQALO` folder, which demonstrates how to connect to a native Ollama instance running outside of Docker. This provides significantly better performance on machines with GPU support.

#### Option B: Cloud Development Track (Azure OpenAI + Azure Search)

**For attendees with Azure subscriptions:**

```bash
dotnet new aichatweb \
  --name CloudAIChat \
  --Framework net9.0 \
  --provider azureopenai \
  --vector-store azuresearch \
  --use-aspire \
  --use-keyless
```

**Requirements:**

- Azure subscription with Azure OpenAI access
- Deployed models: `gpt-4o-mini` and `text-embedding-3-small`
- Azure AI Search service

### Step 4: Follow the Microsoft QuickStart Guide

The detailed configuration steps vary based on your chosen track. Microsoft provides comprehensive guidance:

📚 **Follow the official QuickStart guide here:**  
[**Microsoft Learn: Create a .NET AI app using the AI app template**](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/ai-templates?tabs=visual-studio%2Cconfigure-visual-studio%2Cconfigure-visual-studio-aspire&pivots=github-models)

The QuickStart will guide you through:

- Configuring your chosen AI provider
- Setting up authentication (for cloud track)
- Running the application
- Understanding the generated code structure

### Step 5: Explore the Generated Application

1. **Open the solution** in your preferred IDE:

   ```bash
   # For VS Code
   code .
   
   # For Visual Studio
   # Open the .sln file through the IDE
   ```

2. **Review the key components:**
   - `Program.cs` - Service registration and configuration
   - `Components/Pages/Chat.razor` - Chat UI implementation
   - `wwwroot/Data/` - Sample documents for ingestion
   - `*.AppHost/Program.cs` - Aspire orchestration (if enabled)

3. **Run the application**:

   ```bash
   # Using Aspire
   dotnet run --project LocalAIChat.AppHost
   ```

### Step 6: Test the Application

1. **Navigate to the application** URL (shown in terminal output)
2. **Test chat functionality** with sample prompts
3. **Verify citations** are working for document-based answers

### Step 7: Commit to GitHub

1. **Stage your changes**:

   ```bash
   # Return to your repository root (the repository from Exercise 1)
   cd ~/vsl25sdhol  # Or cd ~/[your-repository-name]
   
   # Now stage all the new AI application files
   git add .
   ```

2. **Create a meaningful commit**:

   ```bash
   git commit -m "Add AI chat application using .NET AI templates

   - Configured with [Ollama/Azure OpenAI] for chat
   - Integrated [Qdrant/Azure Search] for vector storage
   - Enabled Aspire for orchestration
   - Added sample documents for RAG testing"
   ```

3. **Push to GitHub**:

   ```bash
   git push origin main
   ```

### Step 8: Update GitHub Actions Workflow

1. **Edit your CI workflow** from Exercise 6:

   ```bash
   nano .github/workflows/ci.yml
   ```

2. **Add a job** to build your AI application:

   ```yaml
   ai-app-build:
     runs-on: ubuntu-latest
     needs: build  # Run after console app build
     
     steps:
     - uses: actions/checkout@v4
     
     - name: Setup .NET
       uses: actions/setup-dotnet@v4
       with:
         dotnet-version: '9.0.x'
     
     - name: Install .NET Aspire workload
       run: dotnet workload install aspire
     
     - name: Restore AI App
       run: dotnet restore src/AIChat/**/*.csproj
     
     - name: Build AI App
       run: dotnet build src/AIChat/**/*.csproj --no-restore --configuration Release
     
     - name: Publish AI App
       run: dotnet publish src/AIChat/**/*.csproj --no-build --configuration Release
   ```

3. **Commit and push** the workflow update:

   ```bash
   git add .github/workflows/ci.yml
   git commit -m "Add AI application to CI pipeline"
   git push origin main
   ```

## Verification Steps

- [ ] Template package installed successfully
- [ ] AI application created with chosen configuration
- [ ] Application runs locally and responds to chat prompts
- [ ] Document upload and RAG features work (if configured)
- [ ] Code committed and pushed to GitHub
- [ ] GitHub Actions workflow builds the AI application successfully

## Troubleshooting

### Template Installation Issues

- Ensure .NET 9.0 SDK is installed: `dotnet --version`
- Clear NuGet cache if needed: `dotnet nuget locals all --clear`

### Local Track (Ollama) Issues

- Verify Ollama is running: `ollama serve`
- Pull required models: `ollama pull llama3.2` and `ollama pull all-minilm`
- Check Ollama endpoint: Default is `http://localhost:11434`

### Cloud Track (Azure) Issues

- Verify Azure CLI login: `az account show`
- Check model deployments match template expectations
- Ensure proper RBAC roles for Azure OpenAI access

### Aspire Issues

- Install Aspire workload: `dotnet workload install aspire`
- Ensure Docker Desktop is running for container dependencies
- Check port conflicts if dashboard doesn't load

## Key Takeaways

1. **.NET AI Templates** accelerate AI application development by providing pre-configured starting points
2. **Abstraction layers** (`Microsoft.Extensions.AI`) prevent vendor lock-in
3. **Multiple deployment options** support both local development and cloud scale
4. **.NET Aspire integration** provides production-ready orchestration
5. **RAG capabilities** are built-in with vector store support
6. **GitHub Actions** can build and validate AI applications in CI/CD pipelines

## Additional Resources

- 📖 [Official QuickStart Guide](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/ai-templates)
- 📝 [Preview 1 Announcement](https://devblogs.microsoft.com/dotnet/announcing-dotnet-ai-template-preview1/)
- 📝 [Preview 2 Announcement](https://devblogs.microsoft.com/dotnet/announcing-dotnet-ai-template-preview2/)
- 🔍 [Community Deep Dive](https://andrewlock.net/exploring-the-new-ai-chat-template/)
- 🎯 [Microsoft.Extensions.AI Documentation](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai)

## Next Steps

With your AI application created and integrated into your CI/CD pipeline, you now have a foundation for building intelligent applications. In the next exercise (when available), we'll explore advanced scenarios such as:

- Custom prompt engineering
- Multi-modal AI capabilities
- Advanced RAG patterns
- Production deployment strategies

**Congratulations!** You've successfully created an AI-powered application using Microsoft's .NET AI templates and integrated it into your DevOps workflow! 🎉
