using Microsoft.Extensions.AI;

namespace AChatSA.AI.Services;

public interface ISuggestionService
{
    Task<string[]?> GenerateSuggestionsAsync(IReadOnlyList<ChatMessage> messages, CancellationToken cancellationToken = default);
}

