# VSLIVE! 2025 San Diego - Hands-On Lab Exercises

**Build a Copilot Agent Now with C# and Modern DevOps**

Welcome to the hands-on exercises for building AI-powered applications with C# and modern DevOps practices. This workshop covers GitHub Copilot integration, local AI development with Ollama, and deployment strategies using .NET Aspire.

## Workshop Overview

**Duration**: 9:00 AM - 6:00 PM  
**Level**: Intermediate  
**Prerequisites**: Basic C# knowledge, Git familiarity, Docker Desktop

## Learning Objectives

By the end of this workshop, you will:

1. **Master GitHub development tools** including Copilot, Codespaces, and Actions
2. **Build AI-powered applications** using .NET Aspire and Microsoft.Extensions.AI
3. **Implement local AI solutions** with Ollama for self-hosted deployments
4. **Apply DevOps best practices** including CI/CD pipelines and security scanning

## Exercise Progression

### Part 1: GitHub Foundations (Exercises 1-6)

These exercises establish the foundation for modern AI development using GitHub's platform.

#### [Exercise 1: GitHub Repository Setup](./01-github-repository-setup.md)

- Create and configure public GitHub repository
- Add essential repository files (.gitignore, .gitattributes, README, license)
- Establish proper repository structure and initial commits
- **Duration**: 20 minutes
- **Status**: ✅ Exercise available

#### [Exercise 2: GitHub Copilot Configuration](./02-github-copilot-configuration.md)

- Verify and configure GitHub Copilot access
- Test AI-powered code completion and chat features
- Learn best practices for AI-assisted development
- **Duration**: 15 minutes
- **Status**: ✅ Exercise available

#### [Exercise 3: GitHub Models Exploration](./03-github-models-exploration.md)

- Navigate GitHub Models marketplace and explore available AI models
- Compare different models (OpenAI GPT-4o-mini vs Mistral Nemo)
- Experiment with system prompts and model parameters
- **Duration**: 30 minutes
- **Status**: ✅ Exercise available

#### [Exercise 4: Codespaces and Code Generation](./04-codespaces-code-generation.md)

- Set up GitHub Codespaces for cloud development
- Generate and implement AI integration code using GitHub Models
- Create functional .NET 9.0 console application with AI chat
- Intentionally commit security vulnerability for learning purposes
- **Duration**: 45 minutes
- **Status**: ✅ Exercise available

#### [Exercise 5: GitHub Advanced Security](./05-github-advanced-security.md)

- Experience automatic secret detection in GitHub Advanced Security
- Enable push protection to prevent future security issues
- Implement secure secret management using .NET Secret Manager
- Fix security vulnerability using GitHub Copilot guidance
- **Duration**: 30 minutes
- **Status**: ✅ Exercise available

#### [Exercise 6: GitHub Actions CI Setup](./06-github-actions-ci.md)

- Create continuous integration workflow with GitHub Actions
- Implement automated building, testing, and artifact publishing
- Test CI integration with pull request workflow
- **Duration**: 20 minutes
- **Status**: ✅ Exercise available

### Part 2: AI Application Development (Exercises 7-8)

Build AI-powered applications using Microsoft's templates and modern development practices.

#### [Exercise 7: .NET AI Templates](./07-dotnet-ai-templates.md)

- Install and explore Microsoft's .NET AI templates
- Create an AI chat application with local (Ollama/Qdrant) or cloud (Azure) configuration
- Enable .NET Aspire integration for orchestration
- Configure RAG capabilities with vector stores
- Integrate with GitHub CI/CD pipeline
- **Duration**: 45 minutes
- **Status**: ✅ Exercise available

#### [Exercise 8: GitHub Actions Deployment Workflow](./08-github-actions-deployment.md)

- Configure GitHub Actions workflows for .NET Aspire deployment
- Set up self-hosted runners for local deployment (local track)
- Deploy to Azure Container Apps using azd (cloud track)
- Understand deployment trade-offs between containerized and native services
- Implement CI/CD pipelines for AI applications
- **Duration**: 60 minutes
- **Status**: ✅ Exercise available

### Part 3: Advanced Integration (Exercise 9)

Explore advanced AI integration patterns using industry-standard protocols.

#### [Exercise 9: MCP Integration Exploration](./09-mcp-integration-exploration.md)

- Understand the Model Context Protocol (MCP) and its architecture
- Explore MCP client implementation in the reference solutions
- Learn how to connect AI applications to GitHub as an MCP server
- Trace natural language to GitHub issue creation workflow
- Discover how to extend AI applications with external tool integrations
- **Duration**: 30 minutes
- **Status**: ✅ Exercise available

## Reference Solutions

Complete working implementations are available in the `/solutions` directory:

- **Local Track**: `/solutions/local/OChatQALO` - Full-featured local AI chat with MCP integration
- **Cloud Track**: `/solutions/cloud/AChatSA` - Azure-deployed AI chat with MCP integration

## Prerequisites Checklist

Before starting the exercises, ensure you have:

### Required Tools

- [ ] **IDE**: Visual Studio 2022/VS Code or GitHub Codespaces
- [ ] **Runtime**: .NET 9.0 SDK
- [ ] **Containerization**: Docker Desktop (latest)
- [ ] **Source Control**: Git and GitHub CLI
- [ ] **GitHub Account**: With Copilot access (for exercises 2-6)

### Hardware Requirements

- [ ] **Memory**: 8GB minimum, 16GB recommended
- [ ] **Storage**: 10GB free space for Docker images
- [ ] **Internet**: Stable connection for GitHub and package downloads

## Technology Stack

### Core Technologies

- **.NET 9.0** - Latest framework features
- **C# 13** - Modern language capabilities
- **.NET Aspire** - Cloud-native orchestration
- **ASP.NET Core** - Web application framework
- **Blazor Server** - Interactive UI components

### AI Technologies

- **Microsoft.Extensions.AI** - Unified AI abstractions
- **Ollama** - Local LLM hosting (exercise 7, local track)
- **GitHub Models** - Cloud AI exploration (exercise 3)
- **Model Context Protocol (MCP)** - AI tool integration (exercise 9)

### DevOps Tools

- **GitHub Copilot** - AI-powered development
- **GitHub Codespaces** - Cloud development environment
- **GitHub Actions** - CI/CD automation
- **GitHub Advanced Security** - Security scanning

## Getting Help

During the workshop:

- **Instructor Support**: Raise your hand for immediate assistance
- **Completed Solutions**: Reference `/completed/` folder for working examples
- **Troubleshooting**: Each exercise includes a troubleshooting section

## Common Issues and Solutions

### Docker Issues

- Ensure Docker Desktop is running before starting exercises
- For Ollama compatibility, use Docker Desktop 4.41.1+
- If containers fail to start, check Docker resource limits

### Certificate Issues

- Trust development certificates: `dotnet dev-certs https --trust`
- Clear browser cache if certificate warnings persist

### Package Restore Issues

- Clear NuGet cache: `dotnet nuget locals all --clear`
- Use verbose logging: `dotnet restore --verbosity detailed`

## Workshop Resources

- **Repository**: This hands-on lab repository
- **Reference Solutions**: `/solutions/` - Complete implementations with MCP integration
- **Documentation**: [Microsoft Learn - .NET Aspire](https://learn.microsoft.com/dotnet/aspire)
- **MCP Specification**: [Model Context Protocol](https://modelcontextprotocol.io)
- **Community**: [GitHub Discussions](https://github.com/discussions)

## Quick Start

Ready to begin? Start with [Exercise 1: GitHub Repository Setup](./01-github-repository-setup.md) to establish your development foundation.

**Recommended Path**:

1. Complete Exercises 1-6 for GitHub foundations
2. Work through Exercise 7 to create an AI application using templates
3. Deploy your application with Exercise 8 (local or cloud track)
4. Explore advanced MCP integration in Exercise 9
5. Experiment with modifications and enhancements

Let's build something amazing together! 🚀
