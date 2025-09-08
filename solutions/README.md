# AI Chat Solutions - Local and Cloud

Two AI chat application solutions demonstrating both self-hosted (local) and cloud-based architectures for document question-answering capabilities. These solutions showcase modern .NET development with AI models, vector databases, and containerized services.

## Solutions Overview

| Solution | Location | Description | Documentation |
|----------|----------|-------------|---------------|
| **OChatQALO** | [`solutions/local/`](./local/) | Self-hosted AI chat using Ollama and Qdrant with GitHub MCP integration | [Local README](./local/README.md) |
| **AChatSA** | [`solutions/cloud/`](./cloud/) | Azure-based AI chat with automatic provisioning and GitHub MCP integration | [Cloud README](./cloud/README.md) |

### Key Features

Both solutions include:

- AI-powered chat with document Q&A capabilities
- Vector search for semantic document retrieval
- **GitHub MCP (Model Context Protocol) client support** for creating and managing GitHub issues from natural language requests

## Quick Start

### Local Solution (OChatQALO)

```bash
cd solutions/local
dotnet run --project OChatQALO/OChatQALO.AppHost/OChatQALO.AppHost.csproj
```

See [Local Solution README](./local/README.md) for detailed setup instructions.

### Cloud Solution (AChatSA)

```bash
cd solutions/cloud
azd up  # Provision and deploy to Azure
```

See [Cloud Solution README](./cloud/README.md) for detailed setup instructions.

## System Requirements

### Operating Systems

- **Windows 10/11** (latest patch)
- **macOS Sequoia** (latest patch)
- **Linux** (Ubuntu 22.04+ or equivalent)

### Hardware Requirements

- **CPU:** 4+ cores (8+ recommended)
- **RAM:**
  - Minimum: 8 GB (works but slow)
  - Recommended: 16 GB+
  - Ideal: 32 GB+ for smooth local LLM performance
- **Storage:** 20-25 GB free space for Docker images and models
- **Network:** Internet connection for initial setup and model downloads

### Local Administrator Rights

Required for installing Docker, .NET SDK, and configuring containers.

## Common Prerequisites

All solutions require these core tools:

### 1. Git

- **Download:** <https://git-scm.com/downloads>
- **Verify:** `git --version`

### 2. .NET SDK 9.x

- **Download:** <https://dotnet.microsoft.com/download>
- **Install:** .NET 9.0 SDK (latest)
- **Verify:** `dotnet --info`

### 3. Docker Desktop

- **Download:** <https://www.docker.com/products/docker-desktop/>
- **Configuration:**
  - Assign ≥ 4 CPUs and 8-16 GB RAM to Docker
  - Windows: Enable WSL 2 backend & virtualization in BIOS/UEFI
- **Verify:** `docker run hello-world`
- **Note:** Requires Docker Desktop 4.41.1+ for Ollama compatibility

## Solution-Specific Requirements

### Local Solution (OChatQALO)

- **Ollama** for local LLM hosting
- No cloud accounts or API keys required
- See [Local Solution README](./local/README.md#prerequisites)

### Cloud Solution (AChatSA)

- **Azure Developer CLI (azd)** for provisioning
- **Azure CLI** for resource management
- **Azure Subscription** with appropriate permissions
- See [Cloud Solution README](./cloud/README.md#prerequisites)

## Architecture Pattern

Both solutions use the **.NET Aspire AppHost** pattern:

```text
Solution/
├── *.AppHost/          # Orchestration and service discovery
├── *.Web/              # Web application with chat interface
├── *.AI/               # AI service layer
├── *.DataIngestion/    # Document processing and vector storage
├── *.ServiceDefaults/  # Shared configuration and telemetry
└── *.Tests/            # Unit tests
```

## Common Development Tools

### IDEs and Editors

#### Visual Studio 2022

- Professional or Enterprise edition (17.14.13+)
- Required Workloads:
  - ASP.NET and web development
  - .NET desktop development
  - Azure development (for cloud solution)

#### Visual Studio Code

- Required Extensions:
  - C# Dev Kit (ms-dotnettools.csdevkit)
  - C# (ms-dotnettools.csharp)
  - .NET Install Tool (ms-dotnettools.vscode-dotnet-runtime)
- Optional Extensions:
  - Docker (ms-azuretools.vscode-docker)
  - GitHub Copilot (GitHub.copilot)

## Common Troubleshooting

### HTTPS Certificate Trust

First-time runners may need to trust the localhost certificate:

```bash
dotnet dev-certs https --trust
```

### Docker Issues

```bash
# Ensure Docker Desktop is running
docker ps

# Check Docker version
docker --version

# Clean up Docker resources if needed
docker system prune
```

### Port Conflicts

If you encounter port binding errors:

- Close other applications using ports 5000-8000
- Check Aspire dashboard for port assignments
- Restart the application

### Build Issues

```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

## Technology Stack

### Core Technologies (Both Solutions)

- **.NET 9.0** with C# 13
- **.NET Aspire** for orchestration and service management
- **ASP.NET Core** web framework
- **Docker Desktop** for container orchestration
- **Microsoft.Extensions.AI** for unified AI abstractions
- **Semantic Kernel** for AI orchestration

### Solution-Specific Technologies

See individual README files for detailed technology stacks:

- [Local Solution Technologies](./local/README.md#technology-stack)
- [Cloud Solution Technologies](./cloud/README.md#technology-stack)

### GitHub MCP Integration

Both solutions include a **Model Context Protocol (MCP) client** that connects to the GitHub MCP server, enabling:

- Natural language creation of GitHub issues
- Feature request management through conversational AI
- Integration with existing GitHub workflows

**Prerequisites for MCP**:

- GitHub Copilot subscription (required for MCP server access)
- Fine-grained Personal Access Token with Issues permissions
- Target repository with issues enabled

For detailed MCP setup:

- [Local Solution MCP Setup](./local/GITHUB_MCP_SETUP.md)
- [Cloud Solution MCP Setup](./cloud/GITHUB_MCP_SETUP.md)

## Performance Optimization

### General Tips

1. Allocate sufficient RAM to Docker Desktop (8-16 GB)
2. Use SSD storage for better I/O performance
3. Close unnecessary applications during AI processing
4. Monitor resource usage via Task Manager/Activity Monitor

### Hardware Recommendations

| Usage Level | CPU | RAM | Storage |
|------------|-----|-----|---------|
| Minimum | 4 cores | 8 GB | 20 GB SSD |
| Recommended | 6 cores | 16 GB | 25 GB SSD |
| Ideal | 8+ cores | 32 GB | 40+ GB SSD |

## Additional Resources

### General Documentation

- [.NET Documentation](https://learn.microsoft.com/dotnet/)
- [.NET Aspire Documentation](https://learn.microsoft.com/dotnet/aspire/)
- [AI for .NET Developers](https://learn.microsoft.com/dotnet/ai/)
- [Docker Documentation](https://docs.docker.com/)

### Solution-Specific Documentation

- [Local Solution Resources](./local/README.md#additional-resources)
- [Cloud Solution Resources](./cloud/README.md#additional-resources)

## Contributing

This is a hands-on lab repository for VSLIVE! 2025 San Diego. For questions or issues during the lab, please ask your instructor.

## License

See LICENSE file in the repository root.

---

*Last Updated: January 2025*
