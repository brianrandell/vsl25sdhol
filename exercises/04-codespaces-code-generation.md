# Exercise 4: Codespaces and Code Generation

**Duration**: 45 minutes  
**Prerequisites**: GitHub repository from Exercise 1, GitHub Models tab open

## Learning Objectives

By the end of this exercise, you will:

- Set up and use GitHub Codespaces for cloud development
- Generate code using GitHub Models Code feature
- Create a functional .NET 9.0 console application
- Integrate GitHub Models API into a C# application
- Understand the intentional security flaw we'll fix later
- Experience the full development cycle in the cloud

## Overview

This exercise combines GitHub Models with GitHub Codespaces to create a real application. You'll generate code using AI, then build and test it in a cloud development environment. **Important**: We will intentionally commit a GitHub Personal Access Token to demonstrate security scanning in Exercise 5.

## Step-by-Step Instructions

### Step 1: Open GitHub Codespaces

**Keep your GitHub Models tab open** - you'll need it throughout this exercise.

1. **In a new browser tab**, navigate to your repository created in Exercise 1
2. **Click the green "Code" button**
3. **Select the "Codespaces" tab**
4. **Click "Create codespace on main"**
5. **Wait for Codespaces to initialize** (this may take 2-3 minutes)

You should now have:
- **Tab 1**: GitHub Models (keep this open)
- **Tab 2**: GitHub Codespaces with VS Code interface

### Step 2: Explore GitHub Models Code Feature

1. **Switch to your GitHub Models tab**
2. **Ensure OpenAI GPT-4o-mini is selected**
3. **Look for the "Code" section or feature** (may be a separate tab or button)
4. **Examine the available code generation options**:
   - **JavaScript**: Client-side implementations
   - **C#**: .NET applications
   - **REST**: Direct API calls
   - **OpenAI SDK**: Using OpenAI client libraries
   - **Azure AI Inference SDK**: Using Azure's unified interface

### Step 3: Generate C# Code with OpenAI SDK

1. **In GitHub Models, select the "C#" language option**
2. **Choose "OpenAI SDK" as the implementation method**
3. **You should see code similar to this** (GitHub will generate it):

```csharp
/*
Run this model in C#.

> dotnet add package OpenAI
*/
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

// To authenticate with the model you will need to generate a personal access token (PAT) in your GitHub settings. 
// Create your PAT token by following instructions here: https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens
var credential = System.Environment.GetEnvironmentVariable("GITHUB_TOKEN");

var openAIOptions = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};

var client = new ChatClient("openai/gpt-4o-mini", new ApiKeyCredential(credential), openAIOptions);

List<ChatMessage> messages = new List<ChatMessage>()
{
    new SystemChatMessage(""),
    new UserChatMessage("Can you explain the basics of machine learning?"),
};

var requestOptions = new ChatCompletionOptions()
{
    Temperature = 1,
    MaxOutputTokenCount = 4096,
};

var response = client.CompleteChat(messages, requestOptions);
System.Console.WriteLine(response.Value.Content[0].Text);
```

4. **Copy this generated code** to your clipboard

### Step 4: Create .NET 9.0 Console Application in Codespaces

Switch back to your Codespaces tab:

1. **Open the terminal** in Codespaces
2. **Navigate to the src directory**:
   ```bash
   cd src
   ```

3. **Create a new console application**:
   ```bash
   dotnet new console -n AIConsoleApp -f net8.0
   ```

4. **Navigate to the project directory**:
   ```bash
   cd AIConsoleApp
   ```

5. **Add the OpenAI package** (as indicated in the generated code):
   ```bash
   dotnet add package OpenAI
   ```

### Step 5: Implement the Generated Code

1. **Open the `Program.cs` file** in Codespaces
2. **Replace all existing content** with the generated code from GitHub Models
3. **Modify the code to hard-code your GitHub PAT** (⚠️ **Intentional Security Issue**):
   
   Change this line:
   ```csharp
   var credential = System.Environment.GetEnvironmentVariable("GITHUB_TOKEN");
   ```
   
   To this (you'll need to create a PAT first):
   ```csharp
   var credential = "YOUR_GITHUB_PAT_HERE"; // We'll replace this with YOUR actual PAT
   ```

### Step 6: Create GitHub Personal Access Token

1. **Open a new browser tab**
2. **Navigate to GitHub Settings**: Click profile picture → Settings
3. **Go to Developer settings** → **Personal access tokens** → **Tokens (classic)**
4. **Click "Generate new token" and select "Generate new token (classic)"**
5. **Configure the token**:
   - **Note**: `VSLIVE 2025 Lab Token`
   - **Expiration**: 7 days (or custom date after the workshop)
   - **Scopes**: No special scopes needed (leave unchecked for basic access)
6. **Click "Generate token"**
7. **Copy the token immediately** (you won't see it again)

### Step 7: Update Code with Your PAT

> [!WARNING]  
> ⚠️ **Security Warning**: This is intentionally insecure for educational purposes!

1. **Back in Codespaces, in Program.cs**
2. **Replace `"YOUR_GITHUB_PAT_HERE"`** with your actual token:
   ```csharp
   var credential = "ghp_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"; // Your actual PAT
   ```

3. **Customize the conversation**:
   ```csharp
   List<ChatMessage> messages = new List<ChatMessage>()
   {
       new SystemChatMessage("You are a helpful C# programming assistant."),
       new UserChatMessage("Explain async/await in C# with a simple example."),
   };
   ```

### Step 8: Test the Application

1. **Build the application**:
   ```bash
   dotnet build
   ```

2. **Run the application**:
   ```bash
   dotnet run
   ```

3. **Verify the output**:
   - You should see an AI-generated response about async/await in C#
   - The response should be well-formatted and informative
   - If there are errors, check your PAT and internet connection in Codespaces

### Step 9: Enhance the Application

Let's make it more interactive:

1. **Modify Program.cs** to accept user input:

```csharp
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

// WARNING: This is insecure - we're hard-coding the token for demonstration
var credential = "ghp_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"; // Your PAT here

var openAIOptions = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};

var client = new ChatClient("openai/gpt-4o-mini", new ApiKeyCredential(credential), openAIOptions);

Console.WriteLine("VSLIVE! 2025 - AI Chat Console");
Console.WriteLine("================================");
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
    }
}

Console.WriteLine("\nThanks for using the AI Chat Console!");
```

2. **Test the enhanced version**:
   ```bash
   dotnet run
   ```

3. **Try some questions**:
   - "What's new in C# 13?"
   - "How do I use LINQ to filter a list?"
   - "Explain dependency injection in .NET"
   - Type "exit" when done

### Step 10: Commit Your Code (With Security Issue)

> [!WARNING]
> ⚠️ **This step intentionally commits a security vulnerability**

1. **Stage your changes**:
   ```bash
   git add .
   ```

2. **Commit with your PAT included** (this will trigger security alerts):
   ```bash
   git commit -m "Add AI console app with GitHub Models integration

   - Created .NET 9.0 console application
   - Integrated with GitHub Models API using OpenAI SDK
   - Added interactive chat functionality
   - Using OpenAI GPT-4o-mini model"
   ```

3. **Push to your repository**:
   ```bash
   git push
   ```

## Platform-Specific Notes

### Codespaces Environment
- **Runs on Linux containers** regardless of your local OS
- **Pre-configured with .NET SDK** and development tools
- **Integrated terminal** works identically across platforms
- **VS Code interface** provides consistent experience

### Browser Compatibility
- **Best experience** with Chromium browsers (Edge/Chrome)
- **All features work** in modern browsers
- **Tab management** is important - keep Models tab open

## Troubleshooting

### Problem: "Codespaces failed to start"
**Solution**:
- Check your GitHub account has Codespaces access
- Try refreshing and creating again
- Verify your repository isn't corrupted

### Problem: "Package not found" error
**Solution**:
- Ensure you ran `dotnet add package OpenAI`
- Check internet connectivity in Codespaces
- Try `dotnet restore` manually

### Problem: "Authentication failed" when running
**Solution**:
- Verify your PAT is valid and copied correctly
- Check the PAT hasn't expired
- Ensure no extra spaces in the token string

### Problem: "API rate limit exceeded"
**Solution**:
- GitHub Models has rate limits
- Wait a few minutes between requests
- Consider using a shorter MaxOutputTokenCount

### Problem: "No response from AI"
**Solution**:
- Check your internet connection in Codespaces
- Verify the endpoint URL is correct
- Try with a simpler question first

## Security Note (Important!)

🔒 **What We Just Did (Intentionally)**:
- **Committed a secret (PAT) to a public repository**
- **This is a serious security vulnerability**
- **GitHub Advanced Security will detect this**
- **We'll fix this properly in Exercise 5**

In a real project, you would:
- Use environment variables or secret management
- Never commit tokens to source control
- Use GitHub Advanced Security to prevent this
- Rotate tokens immediately if accidentally exposed

## Verification Checklist

Before proceeding to Exercise 5, ensure you have:

- [ ] Successfully created and ran a GitHub Codespace
- [ ] Generated C# code using GitHub Models
- [ ] Created a .NET 9.0 console application
- [ ] Added the OpenAI package dependency
- [ ] Created a GitHub Personal Access Token
- [ ] Hard-coded the PAT in your application (security issue)
- [ ] Built and ran the application successfully
- [ ] Enhanced the app with interactive user input
- [ ] Committed and pushed code with embedded PAT
- [ ] Can ask questions and get AI responses

## What We've Learned

- **GitHub Codespaces** provides a full cloud development environment
- **GitHub Models Code feature** generates working code for various languages and SDKs
- **Integration is straightforward** - AI platforms provide ready-to-use code
- **Security issues can be easily introduced** when handling API tokens
- **The development workflow** from AI generation to running application is seamless
- **Cloud development** eliminates local setup requirements

## Next Steps

We now have a working AI application, but it contains a serious security vulnerability. In Exercise 5, we'll see how GitHub Advanced Security detects this issue, prevents future occurrences, and learn how to fix it properly using secure coding practices.

**Continue to**: [Exercise 5: GitHub Advanced Security](./05-github-advanced-security.md)