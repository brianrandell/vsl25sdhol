# Exercise 3: GitHub Models Exploration

**Duration**: 30 minutes  
**Prerequisites**: GitHub account, Chromium-based browser (Edge/Chrome)

## Learning Objectives

By the end of this exercise, you will:

- Navigate and use the GitHub Models marketplace
- Understand different AI model capabilities and characteristics
- Compare model performance using GitHub's built-in comparison tools
- Experience hands-on interaction with multiple AI models
- Understand the foundation for AI-powered development

## Overview

GitHub Models provides access to state-of-the-art AI models directly through GitHub's platform. This service allows developers to experiment with different models, compare their capabilities, and integrate AI features into applications without complex setup. In this exercise, we'll explore the platform and compare different models to understand their strengths and use cases.

## Step-by-Step Instructions

### Step 1: Access GitHub Models

1. **Open your Chromium-based browser** (Microsoft Edge or Google Chrome)
2. **Navigate to**: [https://github.com/marketplace/models](https://github.com/marketplace/models)
3. **Sign in** to your GitHub account if prompted
4. **You should see** the GitHub Models marketplace interface

### Step 2: Explore the "Select a Model" Interface

1. **Locate the "Select a Model" dropdown** or interface element
2. **Browse the available models** - you should see options like:
   - OpenAI models (GPT-4o, GPT-4o-mini, GPT-3.5-turbo)
   - Anthropic models (Claude variants)
   - Meta models (Llama variants)
   - Mistral models
   - Microsoft models (Phi variants)

3. **Click on different model categories** to understand the ecosystem:
   - **Text Generation**: For general conversation and text creation
   - **Code Generation**: Specialized for programming tasks
   - **Embedding**: For vector representations of text
   - **Image Generation**: For creating visual content

### Step 3: Focus on OpenAI GPT-4o-mini

1. **Select "OpenAI GPT-4o-mini"** from the model list
2. **Review the model information**:
   - Model description and capabilities (in "**About**" and the associated "**Tags**")
   - Context size (input and output)
   - Free rate limit tier and pricing information

3. **Note the key characteristics on the "Model details page"**:
   - **Speed**: Fast response times
   - **Cost**: Optimized for efficiency
   - **Capability**: Balanced performance for most tasks

### Step 4: Test Basic Chat Functionality

1. **Locate the chat interface** (should be prominently displayed)
2. **Start with a simple prompt**: 
   ```
   Hello! Can you explain what you are and what you're good at?
   ```
3. **Observe the response** and note:
   - Response speed
   - Quality of explanation
   - Conversational tone

4. **Try a technical question**:
   ```
   What are the key differences between async and sync programming in C#?
   ```

### Step 5: Experiment with System Prompts

1. **Click "Parameters"**
1. **Look for "System Prompt"**
2. **Try different system prompt configurations**:

   **Example 1 - Helpful Assistant**:
   ```
   You are a helpful programming instructor teaching a workshop on AI development.
   ```

   **Example 2 - Code Reviewer**:
   ```
   You are a senior software engineer reviewing code for best practices and security issues.
   ```

3. **Test the same question with different system prompts**:
   ```
   How should I handle user input validation in a web application?
   ```

4. **Notice how the system prompt influences**:
   - Response tone and style
   - Level of technical detail
   - Focus areas (teaching vs. reviewing)

### Step 6: Adjust Model Parameters

Explore the other controls available:

1. **Temperature Setting** (if available):
   - Try **Low temperature (0.1-0.3)**: More focused, deterministic responses
   - Try **High temperature (0.7-0.9)**: More creative, varied responses
   - Test with: "Write a function to sort an array"

2. **Max Tokens**:
   - Set a low limit (100 tokens) and ask for a code explanation
   - Set a high limit (4096 tokens) and ask the same question
   - Notice the difference in response length and detail

3. **Top-p**:
   - Experiment with different values
   - Observe how it affects response variety

### Step 7: Use the Compare Feature

This is a key part of the exercise to understand model differences:

1. **Locate the "Compare" button or feature**
2. **Set up a comparison between**:
   - **Model 1**: OpenAI GPT-4o-mini
   - **Model 2**: Mistral Nemo

3. **Test with identical prompts**:

   **Technical Prompt**:
   ```
   Write a C# method that reads a CSV file and returns a list of objects. Include error handling.
   ```

   **Creative Prompt**:
   ```
   Explain the concept of dependency injection using a real-world analogy.
   ```

   **Problem-Solving Prompt**:
   ```
   I have a web API that's running slowly. What are the top 5 things I should investigate?
   ```

4. **For each comparison, note**:
   - **Response Speed**: Which model responds faster?
   - **Code Quality**: Which provides better code examples?
   - **Explanation Style**: Which explains concepts more clearly?
   - **Practical Advice**: Which gives more actionable recommendations?

### Step 8: Document Your Findings

Create notes about your observations:

1. **Model Characteristics**:
   - GPT-4o-mini: [Your observations about speed, quality, style]
   - Mistral Nemo: [Your observations about differences]

2. **Best Use Cases**:
   - When would you choose GPT-4o-mini?
   - When might Mistral Nemo be preferable?

3. **Parameter Effects**:
   - How did temperature changes affect responses?
   - What did you notice about system prompt impacts?

## Advanced Exploration (If Time Permits)

### Try Additional Models

If time allows, experiment with:

1. **Claude models** (if available):
   - Known for detailed, thoughtful responses
   - Often good at following complex instructions

2. **Llama models** (if available):
   - Open-source alternatives
   - Different training approaches

3. **Specialized models**:
   - Code-focused models for programming tasks
   - Embedding models for vector operations

### Test Edge Cases

1. **Very long prompts**: Test context window limits
2. **Code with errors**: See how models handle debugging
3. **Multiple languages**: Test with non-English content
4. **Domain expertise**: Ask about specialized topics

## Platform-Specific Notes

### Browser Compatibility
- **Microsoft Edge**: Optimal performance with GitHub services
- **Google Chrome**: Fully compatible with all features
- **Firefox/Safari**: May work but not officially supported for this lab

### Performance Considerations
- **Response times** may vary based on model load and your internet connection
- **Rate limits** may apply - space out requests if you hit limits
- **Model availability** can change - some models may be temporarily unavailable

## Troubleshooting

### Problem: "Access denied" or "Model unavailable"
**Solution**: 
- Verify you're signed in to GitHub
- Check if your account has Models access
- Try refreshing the page or selecting a different model

### Problem: "Requests are being rate limited"
**Solution**:
- Wait a few minutes between requests
- GitHub Models has usage limits for free access
- Consider the rate limits shown in the interface

### Problem: "Compare feature not working"
**Solution**:
- Ensure both models are available and selected
- Try refreshing the page
- Use the same exact prompt for fair comparison

### Problem: "Responses seem inconsistent"
**Solution**:
- This is normal - AI models have inherent variability
- Try adjusting temperature settings for more consistency
- Consider the randomness as a feature, not a bug

## Key Insights and Takeaways

### Model Selection Criteria

1. **Speed vs. Quality Trade-offs**:
   - Faster models may sacrifice some response quality
   - Larger models typically provide more comprehensive answers
   - Consider your application's real-time requirements

2. **Cost Considerations**:
   - Token usage affects pricing
   - Model size impacts cost per request
   - Balance quality needs with budget constraints

3. **Use Case Matching**:
   - Code generation: Look for programming-optimized models
   - Creative writing: Higher temperature, creative-focused models
   - Analysis tasks: Models with larger context windows

### System Prompt Impact

- **Dramatically affects response style and content**
- **Critical for production applications**
- **Should be tailored to specific use cases**
- **Can enforce quality, format, and behavioral constraints**

### Comparison Methodology

- **Always test with identical prompts for fair comparison**
- **Consider multiple types of tasks (technical, creative, analytical)**
- **Document systematic observations**
- **Remember that "better" depends on your specific needs**

## Verification Checklist

Before proceeding to Exercise 4, ensure you have:

- [ ] Successfully accessed GitHub Models marketplace
- [ ] Explored the model selection interface
- [ ] Tested chat functionality with OpenAI GPT-4o-mini
- [ ] Experimented with system prompts and seen their effects
- [ ] Adjusted model parameters (temperature, max tokens)
- [ ] Used the Compare feature with GPT-4o-mini and Mistral Nemo
- [ ] Documented observations about model differences
- [ ] Understand how system prompts affect responses
- [ ] Can explain trade-offs between different models

## What We've Learned

- **GitHub Models provides easy access** to state-of-the-art AI models
- **Different models have different strengths** and optimal use cases
- **System prompts significantly influence** model behavior and responses
- **Model parameters like temperature** affect response creativity and consistency
- **Comparison testing is essential** for selecting the right model for your needs
- **The foundation is now set** for integrating these models into applications

## Next Steps

Now that you understand the AI models available and their characteristics, we'll move to the practical application phase. In Exercise 4, we'll use GitHub Codespaces to create a real .NET application that integrates with these models, putting our understanding into practice.

**Continue to**: [Exercise 4: Codespaces and Code Generation](./04-codespaces-code-generation.md)