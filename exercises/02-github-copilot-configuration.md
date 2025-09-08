# Exercise 2: GitHub Copilot Configuration

**Duration**: 15 minutes  
**Prerequisites**: GitHub account with Copilot access, Visual Studio 2022 or VS Code

## Learning Objectives

By the end of this exercise, you will:

- Verify your GitHub Copilot subscription status
- Configure Copilot settings for optimal development experience
- Test Copilot functionality in your IDE
- Understand Copilot's capabilities and limitations

## Overview

GitHub Copilot is an AI-powered code completion tool that will be essential throughout this workshop. Before we dive into building applications, we need to ensure Copilot is properly configured and working in your development environment. This exercise covers setup for both Visual Studio 2022 and VS Code across Windows and macOS.

## Step-by-Step Instructions

### Step 1: Verify GitHub Copilot Subscription

1. **Open your browser** and navigate to [GitHub.com](https://github.com)
2. **Sign in** to your GitHub account
3. **Click your profile picture** → **Settings**
4. **Click on "Copilot"** in the left sidebar → **"Features"**
5. **Verify your subscription status**:
   - ✅ **Active Subscription**: You should see "GitHub Copilot Individual" or "GitHub Copilot Business" and a message that it is active for your account
   - ❌ **No Subscription**: If you don't have access or see a message prompting you to "Start using Copilot Free", ask your instructor about trial options

### Step 2: Configure Copilot Settings

While in the GitHub Copilot settings:

1. **Review "Suggestions matching public code"**:
   - ✅ **Recommended**: Leave "Allow" checked for learning purposes
   - 📝 **Note**: In production environments, you might want to block this

2. **Check "Copilot in GitHub.com"**:
   - ✅ **Enable**: This allows Copilot Chat in GitHub web interface

3. **Save any changes**

### Step 3A: Visual Studio 2022 Setup (Windows)

If you're using Visual Studio 2022:

1. **Open Visual Studio 2022**
2. **Check for Copilot extension**:
   - Go to **Extensions** → **Manage Extensions**
   - Search for "GitHub Copilot"
   - **Install if not present**, restart VS if prompted

3. **Sign in to GitHub**:
   - Go to **File** → **Account Settings**
   - **Add GitHub account** if not already connected
   - Sign in with your GitHub credentials

4. **Configure Copilot settings**:
   - Go to **Tools** → **Options**
   - Navigate to **GitHub** → **Copilot**
   - Verify settings:
     - ✅ **Enable GitHub Copilot**: Checked
     - ✅ **Enable inline suggestions**: Checked
     - ✅ **Enable suggestions for comments**: Checked

### Step 3B: VS Code Setup (Windows/macOS)

If you're using Visual Studio Code:

1. **Open VS Code**
2. **Hover over the Copilot icon in the Status Bar and select "Set up Copilot"**
3. **Sign in to GitHub**:
   - Follow the authentication flow in your browser
   - This will automatically configure the Copilot extensions.
4. **Configure Copilot settings**:
   - Go to **File** → **Preferences** → **Settings** (or Code → Settings... → Settings on macOS)
   - Search for "copilot"
   - Familiarize yourself with the available settings

### Step 4: Test Copilot Functionality

Let's create a simple test to verify Copilot is working:

#### For Visual Studio 2022:

1. **Create a new project**:
   - **File** → **New** → **Project**
   - Select **Console App** (.NET 9.0)
   - Name: `CopilotTest`
   - Location: Your desktop or temporary folder

2. **Test Copilot suggestions**:
   - In `Program.cs`, delete the existing content
   - Type: `// Function to calculate the factorial of a number`
   - Press **Enter** and wait for Copilot to suggest code
   - Press **Tab** to accept suggestions

#### For VS Code:

1. **Create test file**:
   - **File** → **New File**
   - Save as `copilot-test.cs` on your desktop

2. **Test Copilot suggestions**:
   - Type: `// Function to calculate the factorial of a number`
   - Press **Enter** and wait for Copilot suggestions
   - Press **Tab** to accept suggestions

### Step 5: Test Copilot Chat

#### Visual Studio 2022:
1. **Open Copilot Chat**: **View** → **GitHub Copilot Chat**
2. **Ask a question**: "How do I read a file in C# async?"
3. **Verify you get a detailed response** with code examples

#### VS Code:
1. **Open Copilot Chat**: Press **Ctrl/Cmd + Shift + I** or use **View** → **Command Palette** → "Chat: Focus on Chat View"
2. **Ask a question**: "How do I read a file in C# async?"
3. **Verify you get a detailed response** with code examples

### Step 6: Understanding Copilot Capabilities

Try these additional tests to understand Copilot's features:

1. **Code completion**: Start typing a function and let Copilot complete it
2. **Comment-driven development**: Write a comment describing what you want, let Copilot generate the code
3. **Code explanation**: Select some code and ask Copilot to explain it
4. **Refactoring suggestions**: Ask Copilot to improve or refactor existing code

## Platform-Specific Notes

### Windows with Visual Studio 2022
- Copilot integrates seamlessly with IntelliSense
- Use Ctrl+Space to manually trigger suggestions
- The Copilot Chat pane docks alongside Solution Explorer

### macOS with VS Code
- Copilot works identically to Windows VS Code
- Use Cmd instead of Ctrl for keyboard shortcuts
- All features are cross-platform compatible

### Windows with VS Code
- Identical functionality to macOS version
- Integrates with Windows Terminal for command-line tasks

## Troubleshooting

### Problem: "GitHub Copilot extension not found"
**Solution**: 
- Ensure you're signed in to the correct GitHub account
- Check your internet connection
- Try restarting your IDE and checking for updates

### Problem: "No suggestions appearing"
**Solution**:
- Verify your GitHub Copilot subscription is active
- Check that the extension is enabled in settings
- Try typing a comment first, then press Enter

### Problem: "Authentication failed"
**Solution**:
- Sign out and sign in again to GitHub in your IDE
- Check if your GitHub account has Copilot access
- Verify you're using the correct GitHub account (not EMU)

### Problem: "Suggestions are not relevant"
**Solution**:
- Try writing more descriptive comments
- Be specific about what you want to achieve
- Remember that Copilot learns from context - provide more code context

## Best Practices

1. **Write clear comments**: Copilot works best with descriptive comments about your intent
2. **Provide context**: The more code context you provide, the better the suggestions
3. **Review suggestions**: Always review and understand the code before accepting
4. **Use Chat for explanations**: When unsure about suggested code, ask Copilot Chat to explain
5. **Iterate**: If the first suggestion isn't perfect, try rephrasing or providing more context

## Verification Checklist

Before proceeding to Exercise 3, ensure you have:

- [ ] Verified active GitHub Copilot subscription
- [ ] Installed and configured Copilot in your IDE
- [ ] Successfully signed in to GitHub from your IDE
- [ ] Tested code suggestions by writing a comment and getting a response
- [ ] Tested Copilot Chat functionality
- [ ] Can accept suggestions using Tab key
- [ ] Understand how to manually trigger suggestions

## What We've Learned

- GitHub Copilot provides AI-powered code suggestions and chat assistance
- It works across different IDEs and platforms consistently
- Comment-driven development is an effective way to use Copilot
- Chat features help explain and improve code
- Always review and understand suggested code before using it

## Next Steps

Now that Copilot is configured and working, we'll explore GitHub Models to understand the AI capabilities that power modern development tools. We'll also see how different AI models compare for various tasks.

**Continue to**: [Exercise 3: GitHub Models Exploration](./03-github-models-exploration.md)