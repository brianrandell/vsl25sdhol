using Microsoft.Extensions.AI;

namespace OChatQALO.AI.Services;

public interface IChatService
{
    Task<ChatResponse> GetResponseAsync(IReadOnlyList<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default);
    Task<TResult> GetResponseAsync<TResult>(IReadOnlyList<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default);
}