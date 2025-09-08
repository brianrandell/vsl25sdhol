using Microsoft.Extensions.AI;

namespace OChatQALO.AI.Services;

public interface ISuggestionService
{
    Task<string[]?> GenerateSuggestionsAsync(IReadOnlyList<ChatMessage> messages, CancellationToken cancellationToken = default);
}