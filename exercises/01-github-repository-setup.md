# Exercise 1: GitHub Repository Setup

**Duration**: 20 minutes  
**Prerequisites**: GitHub account (non-EMU), Chromium-based browser (Edge/Chrome)

## Learning Objectives

By the end of this exercise, you will:

- Create a properly configured public GitHub repository
- Add essential repository files for .NET development
- Understand GitHub repository best practices
- Make your first commit to establish the repository foundation

## Overview

Every modern development project starts with proper source control setup. In this exercise, you'll create a GitHub repository that will serve as the foundation for all subsequent exercises. We'll use a public repository to take advantage of GitHub's free features, including Advanced Security capabilities we'll explore later.

## Step-by-Step Instructions

### Step 1: Create New GitHub Repository

1. **Open your browser** (Microsoft Edge or Google Chrome)
2. **Navigate to GitHub.com** and sign in to your account
   - ⚠️ **Important**: Use a regular GitHub account, not an Enterprise Managed User (EMU) account
3. **Click the "+" icon** in the top-right corner and select "New repository"

   > The labs assume you'll be using your personal account for the labs.

### Step 2: Configure Repository Settings

1. **Repository name**: `vsl25sdhol` (or choose your own descriptive name)

   > **Note**: If you use a different name, you'll need to remember that for other labs.

2. **Description**: `VSLIVE! 2025 San Diego - Copilot Agent Lab`
3. **Visibility**: Select **Public**
   - 📝 **Note**: Public repositories get free GitHub Advanced Security features
4. **Initialize repository options**:
   - ✅ **Check "Add a README file"**
   - ✅ **"Add .gitignore"** → Select **"Visual Studio"** template
   - ✅ **"Add license"** → Select license of your choice (MIT recommended for labs)

### Step 3: Create Repository

1. **Click "Create repository"**
2. **Wait for GitHub to create** your repository with the initial files

### Step 4: Add .gitattributes File

The Visual Studio .gitignore template is comprehensive, but we need to add a .gitattributes file for proper line ending handling across Windows/macOS.

1. **Click "Add file" → "Create new file"**
2. **File name**: `.gitattributes`
3. **File content**:

```gitattributes
# Auto detect text files and perform LF normalization
* text=auto

# Custom for Visual Studio
*.cs     diff=csharp
*.sln    merge=union
*.csproj merge=union
*.vbproj merge=union
*.fsproj merge=union
*.dbproj merge=union

# Standard to msysgit
*.doc  diff=astextplain
*.DOC  diff=astextplain
*.docx diff=astextplain
*.DOCX diff=astextplain
*.dot  diff=astextplain
*.DOT  diff=astextplain
*.pdf  diff=astextplain
*.PDF  diff=astextplain
*.rtf  diff=astextplain
*.RTF  diff=astextplain
```

4. **At the top, click "Commit changes..."**
5. **Commit message**: `Add .gitattributes for cross-platform development`
6. **Leave "Commit directly to the `main` branch" selected**
7. **Click "Commit changes"**

### Step 5: Customize README.md

1. **Click on README.md** to view the file
2. **Click the pencil icon** to edit
3. **Replace the content** with:

````markdown
# VSLIVE! 2025 San Diego - Copilot Agent Lab

This repository contains the hands-on lab exercises for building AI-powered applications with C# and modern DevOps practices.

## Workshop: Build a Copilot Agent Now with C# and Modern DevOps

**Date**: September 8, 2025  
**Event**: Visual Studio Live! San Diego  
**Duration**: Full Day Workshop

## Learning Objectives

- Integrate AI into development workflows using GitHub Copilot
- Build intelligent, agentic workflows for task automation
- Deploy secure, AI-powered applications (local and cloud options)
- Implement modern DevOps practices with GitHub Actions

## Technology Stack

- .NET 9.0 with C# 13
- GitHub Copilot and GitHub Models
- GitHub Advanced Security
- GitHub Actions for CI/CD

## Track Options

This lab offers two deployment tracks:

### Track A: Self-Hosted AI
- Ollama for local LLM hosting
- Qdrant for vector database
- Self-hosted GitHub Actions runners

### Track B: Cloud AI
- Azure OpenAI Services
- Azure AI Search
- Azure Container Apps

## Getting Started

Follow the exercises in order, starting with the common foundation exercises before selecting your preferred track.

## Repository Structure

```
/
├── exercises/          # Lab exercise instructions
├── src/               # Source code developed during lab
├── .github/           # GitHub Actions workflows
└── docs/              # Additional documentation
```

## Prerequisites

- Visual Studio 2022 (Windows) or VS Code (Windows/macOS)
- .NET 9.0 SDK
- Docker Desktop
- Git and GitHub CLI
- GitHub account with Copilot access

## Support

- Raise your hand during the workshop for instructor assistance
- Check exercise documentation for troubleshooting tips
- Collaborate with your neighbors for peer learning

---

**Workshop Instructor**: Brian A. Randell, MCW Technologies  
**Repository Created**: [Current Date]
````

4. **At the top, click "Commit Changes..."**
5. **Commit message**: `Customize README for VSLIVE! 2025 lab`
6. **Click "Commit changes"**

### Step 6: Create Initial Folder Structure

Let's create the basic folder structure we'll use throughout the lab.

1. **Click "<> Code" to return to the main screen**
2. **Click "Add file" → "Create new file"**
3. **File name**: `src/README.md`
4. **Content**:

```markdown
# Source Code

This directory will contain all source code created during the hands-on lab exercises.

## Structure

- `console-app/` - Basic .NET console application (Exercise 4)
- `web-app/` - AI-powered web application (Track-specific exercises)
- `shared/` - Shared libraries and utilities

Code will be added as we progress through the exercises.
```

4. **Commit with message**: `Add initial src directory structure`

5. **Repeat for exercises folder**:
   - **File name**: `exercises/README.md`
   - **Content**:

```markdown
# Lab Exercises

This directory contains links to all lab exercises. Follow the main exercise instructions in the repository root.

```

6. **Commit with message**: `Add exercises directory placeholder`

### Step 7: Verify Repository Setup

1. **Navigate back to your repository root**
2. **Verify you have these files**:
   - ✅ README.md (customized)
   - ✅ .gitignore (Visual Studio template)
   - ✅ .gitattributes (cross-platform)
   - ✅ LICENSE (your chosen license)
   - ✅ src/README.md
   - ✅ exercises/README.md

3. **Check your commit history**:
   - Click "commits" to see your work
   - Should have 4-5 commits with descriptive messages

## Platform-Specific Notes

### Windows with Visual Studio 2022

- The .gitignore template includes Visual Studio-specific exclusions
- .gitattributes handles CRLF line endings properly
- You can clone this repository directly into Visual Studio later

### macOS/Windows with VS Code

- .gitattributes normalizes line endings across platforms
- The repository structure works identically on macOS
- Use VS Code's integrated Git features for future commits

## Troubleshooting

### Problem: "Repository already exists"

**Solution**: Choose a different repository name or check if you already have a repository with that name.

### Problem: "Can't see license options"

**Solution**: Make sure you're creating a public repository. License selection is more limited for private repositories.

### Problem: ".gitignore template not available"

**Solution**: You can manually create a .gitignore file later. The Visual Studio template includes common exclusions for build artifacts and IDE files.

## Verification Checklist

Before proceeding to Exercise 2, ensure you have:

- [ ] Created a public GitHub repository
- [ ] Added README.md with workshop-specific content
- [ ] Added .gitignore (Visual Studio template)
- [ ] Added .gitattributes for cross-platform compatibility
- [ ] Added a license file
- [ ] Created src/ and exercises/ directory structure
- [ ] Made multiple commits with descriptive messages
- [ ] Verified all files are visible in your repository

## Next Steps

Your repository is now properly configured for the hands-on lab. In Exercise 2, we'll configure GitHub Copilot to enhance your development experience with AI-powered coding assistance.

**Continue to**: [Exercise 2: GitHub Copilot Configuration](./02-github-copilot-configuration.md)