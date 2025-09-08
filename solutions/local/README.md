# OChatQALO - Local AI Chat with Q&A

**OChatQALO** (Ollama Chat Q&A Local Orchestrated) is a self-hosted .NET 9 Aspire-based application that provides AI-powered chat with document question-answering capabilities using local models.

## Features

- **100% Local Processing** - No cloud dependencies or API keys required
- **AI-powered chat** using Ollama models (llama3.2 for chat, all-minilm for embeddings)
- **Document ingestion** - Upload and process PDFs and text files
- **Vector search** via Qdrant for semantic document retrieval
- **Web-based interface** with file upload capabilities
- **Containerized architecture** with Docker orchestration
- **Privacy-focused** - All data stays on your machine
- **GitHub MCP Integration** - Create and manage GitHub issues from natural language requests

## Architecture

The solution uses the .NET Aspire AppHost pattern with the following components:

- **OChatQALO.AppHost** - Orchestration and service discovery (main entry point)
- **OChatQALO.Web** - Web application with chat interface
- **OChatQALO.AI** - AI service layer with Ollama integration
- **OChatQALO.DataIngestion** - Document processing and vector storage
- **OChatQALO.ServiceDefaults** - Shared configuration and telemetry
- **Test Projects** - Unit tests for AI and data ingestion components

## Prerequisites

### Required Software

1. **Git** - [Download](https://git-scm.com/downloads)
2. **.NET SDK 9.x** - [Download](https://dotnet.microsoft.com/download)
3. **Docker Desktop** - [Download](https://www.docker.com/products/docker-desktop/)
   - Requires version 4.41.1+ for Ollama compatibility
   - Configure with ≥ 4 CPUs and 8-16 GB RAM
   - Windows: Enable WSL 2 backend
4. **Ollama** - [Download](https://ollama.com/)

### Ollama Model Setup

After installing Ollama, pull the required models:

```bash
# Chat model
ollama pull llama3.2

# Embedding model  
ollama pull all-minilm

# Verify models are downloaded
ollama list
```

### Verify Prerequisites

```bash
# Check all required tools
git --version
dotnet --info
docker run hello-world
ollama --version

# Verify Ollama models
ollama list  # Should show llama3.2 and all-minilm
```

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd vsl25sdholdev/solutions/local
```

### 2. Trust HTTPS Certificate (First-time only)

```bash
dotnet dev-certs https --trust
```

### 3. Build and Run

#### Using Visual Studio 2022

1. Open `OChatQALO.sln` in Visual Studio
2. Set **OChatQALO.AppHost** as startup project (right-click → "Set as Startup Project")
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
   dotnet run --project OChatQALO/OChatQALO.AppHost/OChatQALO.AppHost.csproj
   ```

#### Using Command Line

```bash
# Restore packages
dotnet restore OChatQALO.sln

# Build solution
dotnet build OChatQALO.sln

# Run the application
dotnet run --project OChatQALO/OChatQALO.AppHost/OChatQALO.AppHost.csproj
```

### 4. Access the Application

- The application will automatically open in your browser
- Default URL: `https://localhost:7xxx` (port varies)
- Aspire Dashboard: `https://localhost:17xxx` (for monitoring)

## Usage

1. **Chat Interface** - Ask questions directly to the AI model
2. **Document Upload** - Click the upload button to add PDFs or text files
3. **Vector Search** - Documents are automatically indexed for semantic search
4. **Context-aware Responses** - The AI uses uploaded documents to answer questions

## Development Commands

```bash
# Build specific projects
dotnet build OChatQALO/OChatQALO.Web/OChatQALO.Web.csproj
dotnet build OChatQALO/OChatQALO.AI/OChatQALO.AI.csproj

# Run tests
dotnet test OChatQALO.sln

# Format code
dotnet format OChatQALO.sln

# Clean build artifacts
dotnet clean OChatQALO.sln
```

## Configuration

The application uses `appsettings.json` for configuration:

- **ChatModel**: `llama3.2` (default)
- **EmbeddingsModel**: `all-minilm` (default)
- **Ollama Endpoint**: Configured automatically by Aspire
- **Qdrant Endpoint**: Configured automatically by Aspire

### GitHub MCP Server Configuration

OChatQALO includes support for the GitHub Model Context Protocol (MCP) server, enabling natural language creation of GitHub issues. To configure:

1. **Create a GitHub Fine-Grained Personal Access Token**:
   - Go to GitHub Settings → Developer settings → Personal access tokens → Fine-grained tokens
   - Create a token with: Issues (Read/Write) and Metadata (Read) permissions
   - Scope it to your target repository

2. **Configure User Secrets**:

   ```bash
   cd OChatQALO/OChatQALO.Web
   dotnet user-secrets init
   dotnet user-secrets set "GitHub:PersonalAccessToken" "github_pat_11AAA..."
   dotnet user-secrets set "GitHub:TargetRepository" "owner/repo-name"
   ```

3. **Requirements**:
   - GitHub Copilot subscription (for MCP server access)
   - Target repository must exist and have issues enabled

For detailed setup instructions, see [GITHUB_MCP_SETUP.md](./GITHUB_MCP_SETUP.md)

## Technology Stack

- **.NET 9.0** with C# 13
- **.NET Aspire** for orchestration
- **ASP.NET Core** web framework
- **Ollama** for local LLM hosting
- **Qdrant** vector database (containerized)
- **OllamaSharp** - .NET client for Ollama
- **Microsoft.Extensions.AI** - Unified AI abstractions
- **Semantic Kernel** - AI orchestration framework
- **PdfPig** - PDF document processing

## Troubleshooting

### Ollama Connection Issues

```bash
# Check if Ollama is running
ollama list

# Restart Ollama service if needed
ollama serve
```

### Docker Issues

```bash
# Ensure Docker Desktop is running
docker ps

# Check Docker resources
docker system df

# Clean up if needed
docker system prune
```

### Slow Performance

- **Close unnecessary applications** during local LLM usage
- **Increase Docker Desktop memory allocation** to 12-16 GB
- **Consider smaller models** if running out of memory
- Models run on CPU by default (GPU support requires additional setup)

### Build Issues

```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Clean and rebuild
dotnet clean OChatQALO.sln
dotnet restore OChatQALO.sln
dotnet build OChatQALO.sln
```

### Port Conflicts

If you encounter port binding errors:

- Close other applications using ports 5000-6000 and 7000-8000
- Check Aspire dashboard for port assignments

## Performance Recommendations

### Hardware Requirements

- **Minimum**: 4 cores, 8 GB RAM, 20 GB SSD (slow responses)
- **Recommended**: 4-6 cores, 16 GB RAM, 25 GB SSD
- **Ideal**: 8+ cores, 32 GB RAM, 40+ GB SSD

### Optimization Tips

1. Allocate sufficient RAM to Docker Desktop (8-16 GB)
2. Use SSD storage for Docker volumes
3. Close other resource-intensive applications
4. Consider using quantized models for better performance

## Additional Resources

- [.NET Aspire Documentation](https://learn.microsoft.com/dotnet/aspire/)
- [Ollama Documentation](https://ollama.com/docs)
- [Qdrant Documentation](https://qdrant.tech/documentation/)
- [Semantic Kernel Documentation](https://learn.microsoft.com/semantic-kernel/)

---

*Last Updated: January 2025*
