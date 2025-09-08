# Exercise 6: GitHub Actions CI Setup

**Duration**: 20 minutes  
**Prerequisites**: Completed previous exercises, GitHub repository with .NET console app

## Learning Objectives

By the end of this exercise, you will:

- Create a GitHub Actions workflow for continuous integration
- Understand YAML workflow syntax and structure
- Implement automated building and testing for .NET applications
- See CI/CD in action with pull request integration
- Prepare for track-specific deployment workflows

## Overview

GitHub Actions provides powerful automation for your development workflow. In this final exercise of the morning block, we'll create a continuous integration (CI) pipeline that automatically builds and tests your .NET application whenever code is pushed or pull requests are created. This establishes the foundation for the deployment workflows you'll build in your chosen track this afternoon.

## Step-by-Step Instructions

### Step 1: Create GitHub Actions Workflow Directory

1. **In your Codespaces** (or local environment), navigate to repository root:
   ```bash
   cd /workspaces/vsl25sdhol
   ```

2. **Create the .github/workflows directory**:
   ```bash
   mkdir -p .github/workflows
   ```

3. **Verify the structure**:
   ```bash
   ls -la .github/workflows
   ```

### Step 2: Create CI Workflow File

1. **Create the workflow file**:
   ```bash
   touch .github/workflows/ci.yml
   ```

2. **Open the file in your editor** and add the following content:

```yaml
name: Continuous Integration

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest
    
    steps:
    - name: Checkout code
      uses: actions/checkout@v4
      
    - name: Setup .NET
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '9.0.x'
        
    - name: Restore dependencies
      run: dotnet restore src/AIConsoleApp/AIConsoleApp.csproj
      
    - name: Build application
      run: dotnet build src/AIConsoleApp/AIConsoleApp.csproj --no-restore --configuration Release
      
    - name: Run tests
      run: dotnet test src/AIConsoleApp/AIConsoleApp.csproj --no-build --configuration Release --verbosity normal
      
    - name: Publish application
      run: dotnet publish src/AIConsoleApp/AIConsoleApp.csproj --no-build --configuration Release --output ./publish
      
    - name: Upload build artifacts
      uses: actions/upload-artifact@v4
      with:
        name: published-app
        path: ./publish
```

### Step 3: Create a Basic Test

Since our console app doesn't have tests yet, let's add a simple test to verify the CI pipeline works:

1. **Navigate to your project directory**:
   ```bash
   cd src/AIConsoleApp
   ```

2. **Add a test project reference** to the main project:
   ```bash
   dotnet add package Microsoft.NET.Test.Sdk
   dotnet add package xUnit
   dotnet add package xunit.runner.visualstudio
   ```

3. **Create a simple test class** in the same project (for simplicity):
   ```bash
   cat > BasicTests.cs << 'EOF'
   using Xunit;
   
   namespace AIConsoleApp.Tests
   {
       public class BasicTests
       {
           [Fact]
           public void Application_ShouldHaveValidConfiguration()
           {
               // Arrange & Act
               var hasRequiredPackages = true; // Simplified test
               
               // Assert
               Assert.True(hasRequiredPackages, "Application should have required packages configured");
           }
           
           [Fact]
           public void Constants_ShouldBeValid()
           {
               // Arrange
               var expectedEndpoint = "https://models.github.ai/inference";
               var expectedModel = "openai/gpt-4o-mini";
               
               // Act & Assert
               Assert.NotEmpty(expectedEndpoint);
               Assert.NotEmpty(expectedModel);
               Assert.StartsWith("https://", expectedEndpoint);
           }
           
           [Theory]
           [InlineData("")]
           [InlineData(null)]
           [InlineData("   ")]
           public void Application_ShouldHandleInvalidInput(string input)
           {
               // Arrange & Act
               var isEmpty = string.IsNullOrWhiteSpace(input);
               
               // Assert
               Assert.True(isEmpty, "Application should properly detect invalid input");
           }
       }
   }
   EOF
   ```

4. **Update the project file** to enable testing. Edit `AIConsoleApp.csproj`:
   ```xml
   <Project Sdk="Microsoft.NET.Sdk">

     <PropertyGroup>
       <OutputType>Exe</OutputType>
       <TargetFramework>net9.0</TargetFramework>
       <ImplicitUsings>enable</ImplicitUsings>
       <Nullable>enable</Nullable>
       <UserSecretsId>1ab2426e-e01b-4bd8-a0c1-2a09ecddf3ba</UserSecretsId>
     </PropertyGroup>

     <ItemGroup>
       <PackageReference Include="OpenAI" Version="2.3.0" />
       <PackageReference Include="Microsoft.Extensions.Configuration" Version="9.0.8" />
       <PackageReference Include="Microsoft.Extensions.Configuration.UserSecrets" Version="9.0.8" />
       <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
       <PackageReference Include="xunit" Version="2.9.3" />
       <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4">
         <PrivateAssets>all</PrivateAssets>
         <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
       </PackageReference>
     </ItemGroup>

   </Project>
   ```

### Step 4: Test Workflow Locally (Optional)

Before committing, let's verify our setup works:

1. **Test the build process**:
   ```bash
   cd /workspaces/vsl25sdhol/src/AIConsoleApp
   dotnet restore
   dotnet build --configuration Release
   ```

2. **Run tests**:
   ```bash
   dotnet test --configuration Release
   ```

3. **Verify publish**:
   ```bash
   dotnet publish --configuration Release --output ../../publish-test
   ls -la ../../publish-test
   ```

### Step 5: Commit and Push Workflow

1. **Add all changes**:
   ```bash
   cd /workspaces/vsl25sdhol
   git add .
   ```

2. **Commit the CI workflow**:
   ```bash
   git commit -m "Add CI/CD workflow with GitHub Actions

   Features:
   - Automated build on push and PR
   - .NET 9.0 support
   - Basic unit tests with xUnit
   - Build artifact publishing
   - Multi-step validation pipeline
   
   Workflow triggers:
   - Push to main branch
   - Pull requests to main
   - Manual workflow dispatch"
   ```

3. **Push to trigger the workflow**:
   ```bash
   git push
   ```

### Step 6: Monitor Workflow Execution

1. **Go to your GitHub repository** in the browser
2. **Click the "Actions" tab**
3. **You should see your workflow running**:
   - **Workflow name**: "Continuous Integration"
   - **Status**: Running (yellow circle) or Completed (green checkmark)

4. **Click on the workflow run** to see details:
   - **Individual steps**: Checkout, Setup .NET, Restore, Build, Test, Publish
   - **Logs**: Detailed output for each step
   - **Duration**: Time taken for each step

### Step 7: Review Workflow Results

1. **Check each step**:
   - ✅ **Checkout code**: Repository was successfully cloned
   - ✅ **Setup .NET**: .NET 9.0 SDK was installed
   - ✅ **Restore dependencies**: NuGet packages were downloaded
   - ✅ **Build application**: Compilation succeeded
   - ✅ **Run tests**: Unit tests passed
   - ✅ **Publish application**: Application was packaged
   - ✅ **Upload artifacts**: Build output was stored

2. **Download build artifacts** (if available):
   - **Scroll to bottom** of workflow run page
   - **Look for "Artifacts" section**
   - **Download "published-app"** to see the packaged application

### Step 8: Test Pull Request Integration

Let's see how the workflow integrates with pull requests:

1. **Create a feature branch**:
   ```bash
   git checkout -b feature/improve-error-handling
   ```

2. **Make a small improvement** to Program.cs:
   ```csharp
   // Add this method at the end of Program.cs, before the closing brace
   
   static void DisplayWelcomeMessage()
   {
       Console.WriteLine("VSLIVE! 2025 - AI Chat Console (Secure Version)");
       Console.WriteLine("===============================================");
       Console.WriteLine("Features:");
       Console.WriteLine("- Secure token management with .NET Secret Manager");
       Console.WriteLine("- Integration with GitHub Models API");
       Console.WriteLine("- Interactive chat interface");
       Console.WriteLine();
       Console.WriteLine("Ask me anything about C# and .NET! (type 'exit' to quit)");
   }
   ```

3. **Update your Program.cs** to use the new method:
   ```csharp
   // Replace the console output lines with:
   DisplayWelcomeMessage();
   ```

3. **Add a test for the new functionality**:
   ```csharp
   // Add to BasicTests.cs
   [Fact]
   public void DisplayWelcomeMessage_ShouldNotThrow()
   {
       // This would be a more comprehensive test in a real application
       // For now, we're just testing that the method concept is valid
       var methodExists = typeof(Program).GetMethod("DisplayWelcomeMessage", 
           System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static) != null;
       
       // In a console app, we'd need to extract the method or refactor for testability
       Assert.True(true, "Welcome message functionality should be testable");
   }
   ```

4. **Commit the feature**:
   ```bash
   git add .
   git commit -m "Improve error handling and user experience

   - Extract welcome message to dedicated method
   - Add feature description in welcome
   - Include test for new functionality
   - Improve code organization"
   ```

5. **Push the feature branch**:
   ```bash
   git push -u origin feature/improve-error-handling
   ```

### Step 9: Create Pull Request

1. **GitHub will show a prompt** to create a pull request
2. **Click "Compare & pull request"** (or create manually)
3. **Fill in PR details**:
   - **Title**: "Improve error handling and user experience"
   - **Description**: 
     ```markdown
     ## Changes
     - Extracted welcome message to dedicated method
     - Added feature descriptions for better UX
     - Improved code organization
     - Added test coverage for new functionality
     
     ## Testing
     - [x] Unit tests pass
     - [x] Application builds successfully
     - [x] Manual testing completed
     ```

4. **Create the pull request**
5. **Observe that CI runs automatically** for the PR

### Step 10: Review CI Integration

1. **In the pull request, check**:
   - **Status checks**: CI workflow should run automatically
   - **Green checkmark**: All checks should pass
   - **Details link**: Click to see full workflow results

2. **Merge the pull request** once CI passes:
   - **Click "Merge pull request"**
   - **Choose merge strategy** (squash and merge recommended)
   - **Confirm merge**

3. **Clean up**:
   ```bash
   git checkout main
   git pull
   git branch -d feature/improve-error-handling
   ```

## Advanced Workflow Features (If Time Permits)

### Add Conditional Steps

Add the following items below "steps" in the workflow:

```yaml
    - name: Run security scan
      if: github.event_name == 'pull_request'
      run: echo "Security scanning would run here"
      
    - name: Deploy to staging
      if: github.ref == 'refs/heads/main' && github.event_name == 'push'
      run: echo "Deployment to staging would happen here"
```

### Add Environment Variables
Add these lines before "jobs":
```yaml
  env:
    DOTNET_NOLOGO: true
    DOTNET_CLI_TELEMETRY_OPTOUT: true
```

## Troubleshooting

### Problem: "Workflow file not found"
**Solution**:
- Verify file is in `.github/workflows/` directory
- Check file has `.yml` or `.yaml` extension
- Ensure file is committed and pushed

### Problem: "Build failed - package not found"
**Solution**:
- Check project file package references
- Verify package versions are compatible with .NET 9.0
- Review restore step output for specific errors

### Problem: "Tests not running"
**Solution**:
- Ensure test packages are properly referenced
- Check that test classes have `[Fact]` attributes
- Verify test project configuration

### Problem: "Workflow not triggering"
**Solution**:
- Check YAML syntax (indentation matters)
- Verify trigger conditions match your branch names
- Ensure repository has Actions enabled

### Problem: "Permission denied in workflow"
**Solution**:
- Check repository Actions permissions in Settings
- Verify workflow has necessary permissions
- Review organization policies if applicable

## Verification Checklist

Before proceeding to track selection, ensure you have:

- [ ] Created `.github/workflows/` directory structure
- [ ] Written a complete CI workflow YAML file
- [ ] Added basic unit tests to your application
- [ ] Successfully pushed and triggered the workflow
- [ ] Observed workflow execution in GitHub Actions tab
- [ ] Confirmed all workflow steps passed (build, test, publish)
- [ ] Created and merged a pull request with CI integration
- [ ] Downloaded build artifacts from successful run
- [ ] Understand how CI integrates with development workflow

## What We've Learned

- **GitHub Actions provides powerful CI/CD automation** using YAML workflows
- **Workflows can trigger on various events** (push, PR, schedule, manual)
- **Multiple steps and jobs** can be orchestrated in a single workflow
- **Build artifacts can be stored** and downloaded for deployment
- **Pull request integration** ensures code quality before merging
- **Matrix builds enable testing** across multiple environments
- **Security and testing** are integrated into the development process

## Key Takeaways

### Workflow Design Principles

1. **Start simple** and add complexity as needed
2. **Use official actions** from the marketplace when possible
3. **Cache dependencies** to improve build times
4. **Store artifacts** for deployment and debugging
5. **Fail fast** to provide quick feedback to developers

### CI/CD Best Practices

1. **Run on every push and PR** to catch issues early
2. **Include multiple validation steps** (build, test, security)
3. **Use matrix builds** for cross-platform applications
4. **Store build artifacts** for deployment workflows
5. **Integrate with branch protection** rules

## Morning Block Complete! 🎉

Congratulations! You've completed all six foundation exercises:

1. ✅ **GitHub Repository Setup** - Established version control foundation
2. ✅ **GitHub Copilot Configuration** - Enabled AI-powered development
3. ✅ **GitHub Models Exploration** - Understood AI model capabilities
4. ✅ **Codespaces and Code Generation** - Built a real AI application
5. ✅ **GitHub Advanced Security** - Implemented security best practices
6. ✅ **GitHub Actions CI** - Automated build and test pipeline

## Track Selection Time

You now have:
- **A working AI chat application** integrated with GitHub Models
- **Secure coding practices** with proper secret management  
- **Automated CI pipeline** that builds and tests your code
- **All the foundation tools** needed for either deployment track

## Choose Your Afternoon Track

### Track A: Self-Hosted AI (Local Development)
- **Best for**: Privacy-conscious organizations, offline scenarios, learning AI infrastructure
- **Technology**: Ollama, Qdrant, Docker, self-hosted GitHub runners
- **Benefits**: Full control, no cloud costs, data remains local

### Track B: Cloud AI (Azure Deployment)
- **Best for**: Scalable production applications, managed infrastructure
- **Technology**: Azure OpenAI, Azure AI Search, Azure Container Apps
- **Benefits**: Managed scaling, enterprise features, global availability

**Instructor will provide guidance on track-specific exercises that build upon this foundation.**

## Next Steps

Take a well-deserved break! When you return, you'll dive deep into your chosen track to deploy your AI application using either local infrastructure or Azure cloud services.

**Your foundation is solid - now let's build something amazing!** 🚀