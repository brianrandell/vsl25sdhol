# Exercise 5: GitHub Advanced Security

**Duration**: 30 minutes  
**Prerequisites**: Completed Exercise 4 with committed PAT, public GitHub repository

## Learning Objectives

By the end of this exercise, you will:

- Understand how GitHub Advanced Security (GHAS) automatically detects secrets
- Enable push protection to prevent future secret commits
- Experience how security features integrate into the development workflow
- Use GitHub Copilot to implement secure secret management
- Apply best practices for handling sensitive information in code

## Overview

In Exercise 4, we intentionally committed a GitHub Personal Access Token to demonstrate a common security vulnerability. GitHub Advanced Security automatically scans public repositories for exposed secrets. In this exercise, we'll see how GHAS detected our security issue, enable protection features, and fix the vulnerability using secure coding practices.

## Step-by-Step Instructions

### Step 1: Observe Secret Detection

1. **Navigate to your GitHub repository** (the one you created in Exercise 1)
2. **Go to the "Security" tab** at the top of your repository
3. **Look for security alerts** - you should see notifications about detected secrets

If you don't see alerts immediately:
- **Wait 1-2 minutes** - scanning may take time
- **Refresh the page**
- **Check the "Security" tab** for any notifications

### Step 2: Review Secret Scanning Results

1. **Click on "Secret scanning"** in the Security tab (or any security alerts)
2. **Review the detected secret**:
   - **Secret type**: GitHub Personal Access Token
   - **Location**: Your Program.cs file
   - **Status**: Active/Open
   - **Details**: Line number and context

3. **Click on the detected secret** to see details:
   - **File path**: `src/AIConsoleApp/Program.cs`
   - **Line number**: Where your PAT appears
   - **Commit**: The commit that introduced the secret

4. **Note the security implications**:
   - **Public exposure**: Your token is visible to anyone
   - **Potential misuse**: Others could use your token
   - **Account risk**: Unauthorized access to your GitHub account

### Step 3: Enable GitHub Advanced Security Features

Now let's enable protection features to prevent this in the future:

1. **Go to Settings → Security & analysis**
   - In your repository: Settings tab → "Security & analysis" in sidebar

2. **Enable Push Protection**:
   - **Find "Push protection"** section
   - **Click "Enable"** if not already enabled
   - This prevents future commits containing secrets

3. **Verify other security features**:
   - ✅ **Secret scanning**: Should be enabled (auto-enabled for public repos)
   - ✅ **Dependency review**: Should be available
   - ✅ **Code scanning**: Available for setup (we'll use this later)

### Step 4: Test Push Protection

Let's test the protection by trying to commit another PAT:

1. **Go back to your Codespaces** (or open it if closed)

2. **Create a test file** to verify push protection:
   ```bash
   cd /workspaces/vsl25sdhol/src/AIConsoleApp
   echo "# Test file" > test-security.md
   ```

3. **Edit the test file** to include a fake PAT:
   ```bash
   echo "My token is ghp_1234567890abcdefABCDEF1234567890" >> test-security.md
   ```
   📝 **Note**: This is a fake token format that will still trigger detection

4. **Try to commit and push**:
   ```bash
   git add test-security.md
   git commit -m "Test push protection"
   git push
   ```

5. **Observe push protection**:
   - ✅ **Success**: Push should be **blocked** with a security warning
   - **Message**: Should mention detected secrets and push protection
   - **Instructions**: Should provide guidance on how to resolve

6. **Remove the test file** (since we can't push it):
   ```bash
   rm test-security.md
   git reset HEAD~1  # Undo the commit
   ```

### Step 5: Revoke the Exposed PAT

Before fixing the code, let's secure your account:

1. **Go to GitHub Settings** → **Developer settings** → **Personal access tokens** → **Tokens (classic)**
2. **Find your VSLIVE 2025 Lab Token** 
3. **Click "Delete"** to revoke the token
4. **Confirm deletion**

The old token is now invalid, making the exposed version harmless.

### Step 6: Use Copilot to Implement Secure Secret Management

Now let's fix the security issue properly using .NET Secret Manager:

1. **In Codespaces, open Program.cs**
2. **Select the line with the hard-coded PAT**:
   ```csharp
   var credential = "ghp_xxxxxxxxxx..."; // Your old PAT
   ```

3. **Ask GitHub Copilot Chat to help**:
   - **Open Copilot Chat** (Ctrl+Shift+I or View → Command Palette → "Chat: Focus on Chat View")
   - **Select "Agent" mode**
   - **Ask**: "How do I use .NET Secret Manager to securely store a GitHub PAT instead of hard-coding it?"

4. **Follow Copilot's suggestions** to implement secure storage:

   **Expected solution from Copilot**:
   1. Initialize and configure the secrets
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "GitHub:PAT" "<your-token-here>"
   ```
   2. Access the secret in your code
   ```csharp
   // Replace hard-coded credential with secure retrieval
   var configuration = new ConfigurationBuilder()
       .AddUserSecrets<Program>()
       .Build();
   
   var credential = configuration["GitHubToken"] 
       ?? throw new InvalidOperationException("GitHub token not configured. Use 'dotnet user-secrets set GitHubToken YOUR_TOKEN'");
   ```

### Step 7: Implement the Secure Solution

1. **Add required packages** for configuration:
   ```bash
   dotnet add package Microsoft.Extensions.Configuration
   dotnet add package Microsoft.Extensions.Configuration.UserSecrets
   ```

2. **Update Program.cs** with the secure implementation:

```csharp
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using Microsoft.Extensions.Configuration;

// Secure token retrieval using .NET Secret Manager
var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var credential = configuration["GitHubToken"] 
    ?? throw new InvalidOperationException(
        "GitHub token not configured. Run: dotnet user-secrets set GitHubToken YOUR_NEW_TOKEN");

var openAIOptions = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};

var client = new ChatClient("openai/gpt-4o-mini", new ApiKeyCredential(credential), openAIOptions);

Console.WriteLine("VSLIVE! 2025 - AI Chat Console (Secure Version)");
Console.WriteLine("===============================================");
Console.WriteLine("Ask me anything about C# and .NET! (type 'exit' to quit)");

while (true)
{
    Console.Write("\nYour question: ");
    var userInput = Console.ReadLine();
    
    if (string.IsNullOrEmpty(userInput) || userInput.ToLower() == "exit")
        break;

    List<ChatMessage> messages = new List<ChatMessage>()
    {
        new SystemChatMessage("You are a helpful C# and .NET programming expert. Provide clear, concise answers with code examples when appropriate."),
        new UserChatMessage(userInput),
    };

    var requestOptions = new ChatCompletionOptions()
    {
        Temperature = 0.7f,
        MaxOutputTokenCount = 1000,
    };

    try
    {
        Console.WriteLine("\nAI Response:");
        Console.WriteLine("------------");
        var response = client.CompleteChat(messages, requestOptions);
        Console.WriteLine(response.Value.Content[0].Text);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        if (ex.Message.Contains("GitHub token not configured"))
        {
            Console.WriteLine("Please create a new GitHub PAT and configure it using:");
            Console.WriteLine("dotnet user-secrets set GitHubToken YOUR_NEW_TOKEN");
        }
    }
}

Console.WriteLine("\nThanks for using the AI Chat Console!");
```

### Step 8: Configure a New Secure Token

1. **Create a new GitHub PAT** (same process as Exercise 4):
   - GitHub Settings → Developer settings → Personal access tokens → Tokens (classic)
   - Generate new token with same settings
   - **Copy the new token**
2. **Initialize the secret store (updates csproj)**:
   ```bash
   dotnet user-secrets init
   ```

3. **Configure the token securely**:
   ```bash
   dotnet user-secrets set GitHubToken "your_new_pat_here"
   ```

4. **Test the secure version**:
   ```bash
   dotnet run
   ```

5. **Verify it works** by asking a question

### Step 9: Commit the Secure Version

1. **Add an informative README** about security (in repository root):
   ```bash
   cat > SECURITY.md << 'EOF'
   # Security Implementation

   This application uses secure practices for handling sensitive information:

   ## Token Management
   - GitHub PAT is stored using .NET Secret Manager
   - No secrets are committed to source control
   - Tokens are retrieved at runtime from secure storage

   ## Setup Instructions
   1. Generate a GitHub Personal Access Token
   2. Configure it securely: `dotnet user-secrets set GitHubToken YOUR_TOKEN`
   3. Run the application: `dotnet run`

   ## Security Features Enabled
   - GitHub Secret Scanning: Detects exposed secrets
   - Push Protection: Prevents commits containing secrets
   - Secure Configuration: Uses .NET built-in secret management

   EOF
   ```

2. **Commit the secure implementation**:
   ```bash
   git add .
   git commit -m "Implement secure token management

   - Replace hard-coded PAT with .NET Secret Manager
   - Add proper error handling for missing configuration
   - Add SECURITY.md with setup instructions
   - Remove security vulnerability from codebase
   
   Security improvements:
   - No secrets in source control
   - Runtime configuration validation
   - Clear setup instructions for secure deployment"
   ```

3. **Push the changes**:
   ```bash
   git push
   ```

### Step 10: Verify Security Improvements

1. **Check that push succeeded** (no more push protection blocks)
2. **Go to your repository Security tab**
3. **The original secret should still show** (historical detection)
4. **But new commits are clean** of embedded secrets

## Advanced Security Features (If Time Permits)

### Enable Code Scanning

1. **In Repository Settings → Security & analysis**
2. **Find "Code scanning"** section
3. **Click "Set up"** → "Default setup"
4. **Enable CodeQL analysis**
5. **This will scan for security vulnerabilities in your code**

### Review Dependency Scanning

1. **Go to Security tab → "Dependency graph"**
2. **Review your project dependencies**
3. **Check for any known vulnerabilities**
4. **GitHub automatically monitors for security updates**

## Security Best Practices Summary

### ✅ What We Fixed

1. **Removed hard-coded secrets** from source control
2. **Implemented secure configuration** using .NET Secret Manager
3. **Added proper error handling** for missing configuration
4. **Enabled push protection** to prevent future issues
5. **Documented security practices** for team members

### 🔒 Security Principles Applied

1. **Never commit secrets** to version control
2. **Use secure storage mechanisms** (Secret Manager, Azure Key Vault, etc.)
3. **Enable automated security scanning** 
4. **Implement defense in depth** (multiple security layers)
5. **Provide clear security documentation**

## Platform-Specific Notes

### .NET Secret Manager

- **Windows**: Stores secrets in user profile (`%APPDATA%\Microsoft\UserSecrets\`)
- **macOS/Linux**: Stores in `~/.microsoft/usersecrets/`
- **Codespaces**: Works in cloud environment, isolated per workspace
- **Production**: Use Azure Key Vault or similar enterprise solutions

### GitHub Advanced Security

- **Public repositories**: Secret scanning and push protection are free
- **Private repositories**: May require GitHub Advanced Security license
- **Enterprise**: Additional features like custom patterns and API access

## Troubleshooting

### Problem: "Secret scanning alerts not showing"
**Solution**:
- Wait up to 10 minutes for initial scanning
- Ensure repository is public
- Check if the secret format matches known patterns
- Look in Security tab → Secret scanning

### Problem: "Push protection not working"
**Solution**:
- Verify push protection is enabled in Settings
- Try with a known secret format (GitHub PAT pattern)
- Check that you're pushing to the protected repository

### Problem: "User secrets not working in Codespaces"
**Solution**:
- Ensure you're in the correct project directory
- Run `dotnet user-secrets init` if needed
- Check the project file has `<UserSecretsId>` element

### Problem: "New PAT not working"
**Solution**:
- Verify the PAT hasn't expired
- Check that no extra spaces were copied
- Ensure GitHub Models access doesn't require special scopes

## Verification Checklist

Before proceeding to Exercise 6, ensure you have:

- [ ] Observed GitHub's automatic secret detection
- [ ] Reviewed the security alert details
- [ ] Enabled push protection in repository settings
- [ ] Successfully tested push protection (blocked a commit)
- [ ] Revoked the original exposed PAT
- [ ] Used Copilot to learn about secure secret management
- [ ] Implemented .NET Secret Manager for token storage
- [ ] Created and configured a new secure PAT
- [ ] Tested the secure version of your application
- [ ] Committed secure code without embedded secrets
- [ ] Added security documentation

## What We've Learned

- **GitHub Advanced Security automatically detects** exposed secrets in public repositories
- **Push protection prevents** future commits containing sensitive information
- **Secret scanning provides detailed information** about detected vulnerabilities
- **Secure configuration management** is essential for production applications
- **.NET Secret Manager provides** a secure alternative to hard-coded secrets
- **Security is integrated** into the development workflow, not an afterthought
- **GitHub Copilot can assist** with implementing security best practices

## Key Takeaways

### For Development Teams

1. **Enable GHAS features** on all repositories
2. **Train developers** on secure coding practices
3. **Use proper secret management** from day one
4. **Integrate security scanning** into CI/CD pipelines
5. **Respond quickly** to security alerts

### For Production Applications

1. **Use enterprise secret management** (Azure Key Vault, AWS Secrets Manager)
2. **Implement proper error handling** for missing secrets
3. **Monitor and rotate secrets** regularly
4. **Document security requirements** clearly
5. **Test security measures** as part of deployment

## Next Steps

Now that we've secured our application and understand GitHub's security features, we'll implement continuous integration. Exercise 6 will show how to create GitHub Actions workflows that automatically build and test our code while maintaining security best practices.

**Continue to**: [Exercise 6: GitHub Actions CI Setup](./06-github-actions-ci.md)