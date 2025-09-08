using Microsoft.Extensions.AI;

namespace AChatSA.AI.Services;

public interface IEmbeddingService
{
    Task<GeneratedEmbeddings<Embedding<float>>> GenerateEmbeddingsAsync(IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default);
    Task<Embedding<float>> GenerateEmbeddingAsync(string value, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default);
}

