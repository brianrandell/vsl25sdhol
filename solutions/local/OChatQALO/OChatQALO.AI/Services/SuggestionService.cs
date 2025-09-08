using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace OChatQALO.AI.Services;

public class SuggestionService : ISuggestionService
{
    private static readonly string SuggestionPrompt = @"
        Suggest up to 3 follow-up questions that I could ask you to help me complete my task.
        Each suggestion must be a complete sentence, maximum 6 words.
        Each suggestion must be phrased as something that I (the user) would ask you (the assistant) in response to your previous message,
        for example 'How do I do that?' or 'Explain ...'.
        If there are no suggestions, reply with an empty list.
    ";

    private readonly IChatClient _chatClient;
    private readonly ILogger<SuggestionService> _logger;

    public SuggestionService(IChatClient chatClient, ILogger<SuggestionService> logger)
    {
        _chatClient = chatClient;
        _logger = logger;
    }

    public async Task<string[]?> GenerateSuggestionsAsync(IReadOnlyList<ChatMessage> messages, CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity("SuggestionService.GenerateSuggestions");
        activity?.SetTag("messages.count", messages.Count);
        
        _logger.LogInformation("Generating suggestions for {MessageCount} messages", messages.Count);

        try
        {
            var reducedMessages = ReduceMessages(messages).ToList();
            var messagesWithPrompt = reducedMessages.Concat([new ChatMessage(ChatRole.User, SuggestionPrompt)]).ToList();
            
            activity?.SetTag("reduced.messages.count", reducedMessages.Count);
            
            var response = await _chatClient.GetResponseAsync<string[]>(messagesWithPrompt, cancellationToken: cancellationToken);
            
            if (response.TryGetResult(out var suggestions))
            {
                activity?.SetTag("suggestions.count", suggestions.Length);
                _logger.LogInformation("Generated {SuggestionCount} suggestions", suggestions.Length);
                return suggestions;
            }

            _logger.LogWarning("Failed to generate suggestions - no result returned");
            return null;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Error generating suggestions");
            return null;
        }
    }

    private static IEnumerable<ChatMessage> ReduceMessages(IReadOnlyList<ChatMessage> messages)
    {
        // Get any leading system messages, plus up to 5 user/assistant messages
        // This should be enough context to generate suggestions without unnecessarily resending entire conversations when long
        var systemMessages = messages.TakeWhile(m => m.Role == ChatRole.System);
        var otherMessages = messages.Where((m, index) => m.Role == ChatRole.User || m.Role == ChatRole.Assistant)
                                   .Where(m => !string.IsNullOrEmpty(m.Text))
                                   .TakeLast(5);
        return systemMessages.Concat(otherMessages);
    }
}