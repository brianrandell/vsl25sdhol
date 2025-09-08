# Exercise 8: GitHub Actions Deployment Workflow

**Duration**: 60 minutes  
**Prerequisites**: Completed Exercise 7, AI application created with .NET AI templates

## Learning Objectives

By the end of this exercise, you will:

- Configure GitHub Actions workflows for .NET Aspire deployment
- Set up self-hosted runners for local deployment testing
- Configure Azure deployment using Azure Developer CLI (azd)
- Understand deployment implications for containerized vs native services
- Create automated CI/CD pipelines for your AI application
- Handle secrets and authentication properly in workflows

## Overview

In this exercise, you'll create GitHub Actions workflows to deploy the AI application you built in Exercise 7. GitHub Actions provides powerful automation capabilities for continuous integration and deployment (CI/CD) of .NET Aspire applications.

This exercise offers two deployment tracks:

- **Local Track**: Deploy to a self-hosted runner on your machine
- **Cloud Track**: Deploy to Azure Container Apps using azd

Both approaches build on the application you created in Exercise 7, automating the deployment process you performed manually.

## Background: .NET Aspire Deployment Options

### Understanding Deployment Strategies

.NET Aspire applications can be deployed in several ways:

1. **Local Folder Deployment**
   - Uses `dotnet publish` to create a self-contained deployment
   - Suitable for testing and on-premises scenarios
   - Can be framework-dependent or self-contained

2. **Container Deployment**
   - Packages applications as Docker containers
   - Ideal for cloud deployment and microservices
   - Handled automatically by Azure Developer CLI

3. **Hybrid Deployment**
   - Some services run natively (e.g., Ollama for better performance)
   - Others run in containers (e.g., Qdrant for isolation)

### Performance Considerations

When deploying your AI application from Exercise 7:

- **Containerized Ollama**: Runs on CPU only (no GPU acceleration by default)
- **Native Ollama**: Can utilize GPU for significantly faster inference
- **Trade-off**: Containers provide isolation but may sacrifice performance

## Choose Your Deployment Track

Select based on your infrastructure and goals:

- **Part A: Local Deployment** - Test deployment on your own machine
- **Part B: Cloud Deployment** - Deploy to Azure Container Apps

---

## Part A: Local Deployment Track

### Step A1: Set Up Self-Hosted Runner

GitHub Actions can run on self-hosted runners, allowing you to deploy to your local machine or on-premises infrastructure.

1. **Navigate to your GitHub repository** (created in Exercise 1)

2. **Access runner settings**:
   - Go to Settings → Actions → Runners
   - Click "New self-hosted runner"

3. **Choose your operating system** and architecture

4. **Download and configure the runner**:

   **Windows (PowerShell as Administrator):**

   ```powershell
   # Create a folder for the runner
   mkdir actions-runner; cd actions-runner
   
   # Download the latest runner package
   Invoke-WebRequest -Uri https://github.com/actions/runner/releases/download/v2.319.1/actions-runner-win-x64-2.319.1.zip -OutFile actions-runner-win-x64-2.319.1.zip
   
   # Extract the installer
   Add-Type -AssemblyName System.IO.Compression.FileSystem
   [System.IO.Compression.ZipFile]::ExtractToDirectory("$PWD/actions-runner-win-x64-2.319.1.zip", "$PWD")
   ```

   **macOS/Linux:**

   ```bash
   # Create a folder for the runner
   mkdir actions-runner && cd actions-runner
   
   # Download the latest runner package
   curl -o actions-runner-osx-x64-2.319.1.tar.gz -L https://github.com/actions/runner/releases/download/v2.319.1/actions-runner-osx-x64-2.319.1.tar.gz
   
   # Extract the installer
   tar xzf ./actions-runner-osx-x64-2.319.1.tar.gz
   ```

5. **Configure the runner**:

   ```bash
   # Run the configuration (use the token from GitHub UI)
   ./config.sh --url https://github.com/YOUR-USERNAME/YOUR-REPO --token YOUR-TOKEN
   
   # Name your runner and add tags
   # Suggested tags: self-hosted, local-deploy, [os-name]
   ```

6. **Start the runner**:

   ```bash
   # Run interactively for testing
   ./run.sh
   
   # Or install as a service (recommended for production)
   sudo ./svc.sh install
   sudo ./svc.sh start
   ```

### Step A2: Create Local Deployment Workflow

1. **Create workflow file** in your repository:

   ```bash
   mkdir -p .github/workflows
   touch .github/workflows/deploy-local.yml
   ```

2. **Add the following workflow content**:

   ```yaml
   name: Deploy to Local Machine
   
   on:
     workflow_dispatch:  # Manual trigger
     push:
       branches: [ main ]
       paths:
         - 'src/AIChat/**'
   
   env:
     PUBLISH_DIR: C:\deployments\ai-chat  # Windows
     # PUBLISH_DIR: ~/deployments/ai-chat  # macOS/Linux
   
   jobs:
     deploy-local:
       runs-on: self-hosted  # Uses your self-hosted runner
       
       steps:
       - name: Checkout code
         uses: actions/checkout@v4
       
       - name: Setup .NET
         uses: actions/setup-dotnet@v4
         with:
           dotnet-version: '9.0.x'
       
       - name: Install .NET Aspire workload
         run: dotnet workload install aspire
       
       - name: Restore dependencies
         run: dotnet restore src/AIChat/LocalAIChat.sln
       
       - name: Build application
         run: dotnet build src/AIChat/LocalAIChat.sln --configuration Release --no-restore
       
       - name: Publish Aspire application
         run: |
           dotnet publish src/AIChat/LocalAIChat.AppHost/LocalAIChat.AppHost.csproj `
             --configuration Release `
             --output ${{ env.PUBLISH_DIR }} `
             --self-contained true `
             --runtime win-x64  # Or linux-x64, osx-x64
       
       - name: Stop existing deployment (if running)
         run: |
           # Windows PowerShell
           Get-Process -Name "LocalAIChat*" -ErrorAction SilentlyContinue | Stop-Process -Force
           
           # Linux/macOS: pkill -f LocalAIChat || true
         continue-on-error: true
       
       - name: Start application
         run: |
           cd ${{ env.PUBLISH_DIR }}
           Start-Process -FilePath ".\LocalAIChat.AppHost.exe" -WindowStyle Hidden
           
           # Linux/macOS: nohup ./LocalAIChat.AppHost &
       
       - name: Health check
         run: |
           Start-Sleep -Seconds 10
           $response = Invoke-WebRequest -Uri http://localhost:5000/health -UseBasicParsing
           if ($response.StatusCode -ne 200) {
             throw "Health check failed"
           }
           Write-Output "Deployment successful!"
   ```

### Step A3: Deployment Considerations

#### Docker vs Native Services

When deploying locally, understand the implications:

**If using Docker-based Ollama (default with Aspire):**

- ✅ Consistent environment
- ✅ Easy container management
- ❌ CPU-only inference (slower)
- ❌ Additional Docker overhead

**If using native Ollama (requires modification):**

- ✅ GPU acceleration available
- ✅ Better performance
- ❌ Requires Ollama installed on runner
- ❌ More complex configuration

> **💡 Tip**: For better performance, modify your Aspire app to connect to native Ollama:
>
> - Reference the `helpers/local/OChatQALO` solution for examples
> - Configure Ollama as an external service rather than container

#### Folder Structure After Deployment

```text
C:\deployments\ai-chat\  (or ~/deployments/ai-chat)
├── LocalAIChat.AppHost.exe
├── LocalAIChat.Web.dll
├── LocalAIChat.AI.dll
├── LocalAIChat.DataIngestion.dll
├── wwwroot/
│   └── Data/  (sample documents)
├── appsettings.json
└── [.NET runtime files if self-contained]
```

---

## Part B: Cloud Deployment Track (Azure)

### Step B1: Initialize Azure Deployment

Since you've already deployed manually in Exercise 7, you now need to configure automated deployment.

1. **Navigate to your AI application directory**:

   ```bash
   cd ~/vsl25sdhol/src/AIChat  # Or your repository path
   ```

2. **Initialize Azure Developer CLI**:

   ```bash
   azd init
   
   # When prompted:
   # - Select "Use code in the current directory"
   # - Confirm the .NET Aspire AppHost project
   # - Enter environment name (e.g., "production")
   ```

   This creates:
   - `azure.yaml` - Describes services and Azure mappings
   - `.azure/` - Environment-specific configuration

3. **Review the generated `azure.yaml`**:

   ```yaml
   name: CloudAIChat
   metadata:
     template: aspire@v0.1
   services:
     app:
       host: containerapp
       project: ./CloudAIChat.AppHost
   ```

### Step B2: Configure GitHub Actions with azd

1. **Set up the deployment pipeline**:

   ```bash
   azd pipeline config
   
   # This will:
   # 1. Prompt for Azure subscription and location
   # 2. Ask to create/select GitHub repository
   # 3. Configure GitHub secrets automatically
   # 4. Create the workflow file
   ```

2. **Review the generated workflow** (`.github/workflows/azure-dev.yml`):

   ```yaml
   name: Deploy to Azure Container Apps
   
   on:
     workflow_dispatch:
     push:
       branches: [ main ]
       paths:
         - 'src/AIChat/**'
         - 'azure.yaml'
   
   permissions:
     id-token: write
     contents: read
   
   jobs:
     deploy:
       runs-on: ubuntu-latest
       environment: production
       
       steps:
       - name: Checkout
         uses: actions/checkout@v4
       
       - name: Install azd
         uses: Azure/setup-azd@v1.0.0
       
       - name: Log in with Azure (Federated Credentials)
         run: |
           azd auth login `
             --client-id "${{ secrets.AZURE_CLIENT_ID }}" `
             --federated-credential-provider "github" `
             --tenant-id "${{ secrets.AZURE_TENANT_ID }}"
       
       - name: Provision and deploy
         run: |
           azd up --no-prompt
         env:
           AZURE_ENV_NAME: ${{ vars.AZURE_ENV_NAME }}
           AZURE_LOCATION: ${{ vars.AZURE_LOCATION }}
           AZURE_SUBSCRIPTION_ID: ${{ secrets.AZURE_SUBSCRIPTION_ID }}
   ```

### Step B3: Understanding Azure Deployment

#### What `azd up` Does

1. **Provisions Azure resources**:
   - **Resource Group** - Logical container for all resources
   - **Azure Container Registry** - Private Docker registry for storing your application images
   - **Container Apps Environment** - Managed Kubernetes-based environment that hosts Container Apps
   - **Container Apps** - Your web application runs as a Container App within the environment
   - **Log Analytics Workspace** - Centralized logging and monitoring
   - **Managed Identities** - Secure authentication between services

2. **Builds and publishes containers**:
   - Creates Docker images for each service in your application
   - Pushes images to the newly created Azure Container Registry
   - Tags images with version information for deployment tracking

3. **Deploys to Container Apps**:
   - Deploys your web app as a Container App in the Container Apps Environment
   - Configures automatic HTTPS with a generated URL
   - Sets up health checks and auto-scaling rules
   - Applies environment variables and secrets
   - **⚠️ By default, the application is publicly accessible to anyone on the internet!**

#### Cost Considerations

> **💰 Important**: Azure Container Apps and related services charge for:
>
> - **Container Apps**: vCPU and memory allocation, request processing
> - **Container Registry**: Storage for Docker images and bandwidth for pulls
> - **Log Analytics**: Data ingestion and retention
> - **Bandwidth**: Egress charges for data leaving Azure
> - **Public Access Risk**: If your URL is discovered, unexpected usage can increase costs
>
> Monitor costs in Azure Portal and set up budget alerts!

### Step B4: Monitor Deployment

1. **View GitHub Actions progress**:
   - Go to Actions tab in your repository
   - Watch the workflow execution
   - Check logs for each step

2. **Access deployed application**:

   ```bash
   # Get the application URL
   azd show
   
   # Or find in workflow logs under "Deploy application" step
   ```

3. **Monitor in Azure Portal**:
   - Navigate to your Container Apps
   - Check Metrics, Logs, and Live Metrics
   - Review Application Insights (if configured)

### Step B5: CRITICAL - Secure Your Application

> **⚠️ SECURITY WARNING**: Your deployed application is currently **publicly accessible to anyone on the internet!**
>
> Anyone who discovers or guesses your URL can:
>
> - Access your AI chat application
> - Submit queries that consume Azure OpenAI tokens
> - Potentially access any documents you've uploaded
> - Generate costs on your Azure subscription
>
> **You MUST configure authentication immediately after deployment!**

#### Configure Azure Authentication

Follow these steps to secure your Container App with Microsoft Identity authentication:

1. **Navigate to your Container App in Azure Portal**:

   ```bash
   # Get your app name and open Azure Portal
   azd show
   # Look for the Container App name in the output
   ```

2. **Configure Authentication**:
   - In your Container App, go to **Settings** → **Authentication**
   - Click **Add identity provider**
   - Select **Microsoft** as the identity provider

3. **Configure Microsoft Identity Provider**:
   - **Registration type**: Create new app registration
   - **Name**: `[YourAppName]-auth` (e.g., `CloudAIChat-auth`)
   - **Supported account types**: **Current tenant - Single tenant**
   - **Authentication**:
     - Enable "Require authentication"
     - Unauthenticated requests: **HTTP 302 Found redirect: recommended for websites**
   - **Token store**: Enable (allows session management)
   - Click **Add**

4. **Configure Allowed External Redirects** (if needed):
   - Still in Authentication settings
   - Under "Allowed external redirect URLs"
   - Add any external URLs that should be allowed to redirect back after auth

5. **Test Authentication**:

   ```bash
   # Get your application URL
   azd show
   
   # Open in a private/incognito browser window
   # You should be redirected to Microsoft login
   ```

6. **Verify Protection**:
   - Open the URL in a private/incognito browser window
   - Confirm you're redirected to Microsoft sign-in
   - After signing in with your Microsoft/Azure AD account, you should access the app
   - Close the browser and try again - you should be prompted to sign in

#### Additional Security Recommendations

1. **Restrict to Specific Users** (Optional):
   - In Authentication settings, go to the identity provider
   - Configure "Enterprise applications" in Azure AD
   - Add specific users or groups who should have access

2. **Configure IP Restrictions** (Optional):
   - Go to **Settings** → **Ingress**
   - Configure IP restriction rules
   - Allow only specific IP ranges (e.g., your corporate network)

3. **Enable Azure Front Door** (For production):
   - Provides additional security features
   - DDoS protection
   - Web Application Firewall (WAF)

4. **Monitor Access**:
   - Enable Application Insights
   - Set up alerts for unusual activity
   - Review authentication logs regularly

> **📝 Note**: After enabling authentication, users will need to authenticate with their Microsoft account (work/school or personal depending on your configuration) to access the application. Make sure to communicate the URL and access requirements to your intended users.

---

## Common Workflow Components

### Adding Tests to Your Workflow

Enhance either workflow with testing:

```yaml
- name: Run tests
  run: |
    dotnet test src/AIChat/LocalAIChat.AI.Tests/LocalAIChat.AI.Tests.csproj `
      --configuration Release `
      --logger "trx;LogFileName=test-results.trx"

- name: Publish test results
  uses: EnricoMi/publish-unit-test-result-action@v2
  if: always()
  with:
    files: |
      **/*.trx
```

### Secret Management

**For Local Deployment:**

- Store deployment paths as repository secrets
- Use GitHub Secrets for any API keys

**For Azure Deployment:**

- azd automatically configures OIDC authentication
- Secrets are managed via Azure Key Vault
- Connection strings stored securely

## Troubleshooting

### Self-Hosted Runner Issues

**Runner not appearing online:**

- Check firewall rules
- Verify runner service is running
- Ensure GitHub connectivity

**Permission denied errors:**

- Run runner as appropriate user
- Check folder permissions for deployment directory

**Runner going offline:**

```bash
# Check runner status
./run.sh --check

# Restart runner service
sudo ./svc.sh stop
sudo ./svc.sh start
```

### Azure Deployment Issues

**Authentication failures:**

```bash
# Re-authenticate
azd auth login

# Verify subscription
az account show
```

**Resource already exists:**

```bash
# Clean up and retry
azd down --force
azd up
```

**Container build failures:**

- Check Docker Desktop is running
- Verify Dockerfile syntax
- Review build logs in GitHub Actions

### Authentication Configuration Issues

**Problem: "Redirect URI mismatch" error:**

- Go to Azure Portal → App Registrations
- Find your auth app registration
- Add the Container App URL to redirect URIs
- Format: `https://[your-app].azurecontainerapps.io/.auth/login/aad/callback`

**Problem: "Access denied" after authentication:**

- Verify you're signing in with an account in the correct tenant
- Check if your account is assigned to the app (if restricted)
- Review Azure AD conditional access policies

**Problem: "Too many redirects" error:**

- Clear browser cookies and cache
- Ensure authentication is configured correctly
- Check that token store is enabled
- Verify the Container App ingress settings

**Problem: Authentication works but app shows errors:**

- Some app features may expect specific user claims
- Check Application Insights for detailed error logs
- Ensure all required app settings are configured

## Security Best Practices

1. **Enable authentication immediately** after deploying to Azure Container Apps
2. **Never commit secrets** to your repository
3. **Use GitHub Secrets** for sensitive values
4. **Rotate PATs regularly** (they expire)
5. **Limit runner access** to specific repositories
6. **Use OIDC** for Azure authentication (not service principals)
7. **Configure single-tenant authentication** for corporate applications
8. **Monitor access logs** through Application Insights
9. **Set up cost alerts** to detect unexpected usage
10. **Review and audit** authentication settings regularly

## Key Takeaways

1. **Container Apps are PUBLIC by default** - Authentication MUST be configured immediately
2. **Self-hosted runners** enable deployment to on-premises infrastructure
3. **Azure Developer CLI** simplifies cloud deployment significantly
4. **Container Registry** is automatically created to store your Docker images
5. **Performance trade-offs** exist between containerized and native services
6. **Automation** reduces manual errors and speeds up deployment
7. **Single-tenant authentication** provides enterprise-grade security
8. **Proper secret management** is critical for security
9. **Cost monitoring** is essential for cloud deployments
10. **Security is not optional** - Protect your AI applications from unauthorized access

## Additional Resources

- 📖 [Deploy .NET Aspire with GitHub Actions](https://learn.microsoft.com/dotnet/aspire/deployment/azure/aca-deployment-github-actions)
- 📖 [Self-hosted runners documentation](https://docs.github.com/actions/hosting-your-own-runners)
- 📖 [Azure Developer CLI documentation](https://learn.microsoft.com/azure/developer/azure-developer-cli/)
- 📖 [Container Apps Authentication](https://learn.microsoft.com/azure/container-apps/authentication)
- 📖 [Azure Container Registry documentation](https://learn.microsoft.com/azure/container-registry/)
- 📖 [.NET application publishing overview](https://learn.microsoft.com/dotnet/core/deploying/)
- 📖 [Container Apps pricing](https://azure.microsoft.com/pricing/details/container-apps/)

## Next Steps

Congratulations! You've successfully created automated deployment pipelines for your AI application. You now have:

- ✅ A working CI/CD pipeline with GitHub Actions
- ✅ Either local deployment for testing or cloud deployment for production
- ✅ Understanding of deployment trade-offs and best practices
- ✅ A complete DevOps workflow from code to deployment

Consider enhancing your workflow with:

- Staging environments
- Blue-green deployments
- Automated rollback capabilities
- Performance testing
- Security scanning

**Well done!** You've completed the full journey from AI application creation to automated deployment! 🎉
