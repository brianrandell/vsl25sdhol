using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace OChatQALO.AI.Services;

public class ChatService : IChatService
{
    private readonly IChatClient _chatClient;
    private readonly ILogger<ChatService> _logger;

    public ChatService(IChatClient chatClient, ILogger<ChatService> logger)
    {
        _chatClient = chatClient;
        _logger = logger;
    }

    public async Task<ChatResponse> GetResponseAsync(IReadOnlyList<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity("ChatService.GetResponse");
        activity?.SetTag("messages.count", messages.Count);
        
        _logger.LogInformation("Getting chat response for {MessageCount} messages", messages.Count);

        try
        {
            var response = await _chatClient.GetResponseAsync(messages, options, cancellationToken);
            
            activity?.SetTag("response.length", response.Text?.Length ?? 0);
            _logger.LogInformation("Chat response completed with {ResponseLength} characters", response.Text?.Length ?? 0);
            
            return response;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Error getting chat response");
            throw;
        }
    }

    public async Task<TResult> GetResponseAsync<TResult>(IReadOnlyList<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity("ChatService.GetResponseTyped");
        activity?.SetTag("messages.count", messages.Count);
        activity?.SetTag("result.type", typeof(TResult).Name);
        
        _logger.LogInformation("Getting typed chat response for {MessageCount} messages, result type: {ResultType}", messages.Count, typeof(TResult).Name);

        try
        {
            var response = await _chatClient.GetResponseAsync<TResult>(messages, options, cancellationToken: cancellationToken);
            
            _logger.LogInformation("Typed chat response completed for type: {ResultType}", typeof(TResult).Name);
            
            return response.Result;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Error getting typed chat response for type: {ResultType}", typeof(TResult).Name);
            throw;
        }
    }
}