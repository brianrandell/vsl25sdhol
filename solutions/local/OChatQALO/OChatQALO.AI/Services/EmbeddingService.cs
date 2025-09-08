using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace OChatQALO.AI.Services;

public class EmbeddingService : IEmbeddingService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly ILogger<EmbeddingService> _logger;

    public EmbeddingService(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, ILogger<EmbeddingService> logger)
    {
        _embeddingGenerator = embeddingGenerator;
        _logger = logger;
    }

    public async Task<GeneratedEmbeddings<Embedding<float>>> GenerateEmbeddingsAsync(IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        var valuesList = values.ToList();
        using var activity = Activity.Current?.Source.StartActivity("EmbeddingService.GenerateEmbeddings");
        activity?.SetTag("values.count", valuesList.Count);
        
        _logger.LogInformation("Generating embeddings for {ValueCount} values", valuesList.Count);

        try
        {
            var result = await _embeddingGenerator.GenerateAsync(valuesList, options, cancellationToken);
            
            activity?.SetTag("embeddings.count", result.Count);
            activity?.SetTag("embeddings.dimensions", result.FirstOrDefault()?.Vector.Length ?? 0);
            
            _logger.LogInformation("Generated {EmbeddingCount} embeddings with {Dimensions} dimensions", 
                result.Count, result.FirstOrDefault()?.Vector.Length ?? 0);
            
            return result;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Error generating embeddings for {ValueCount} values", valuesList.Count);
            throw;
        }
    }

    public async Task<Embedding<float>> GenerateEmbeddingAsync(string value, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        using var activity = Activity.Current?.Source.StartActivity("EmbeddingService.GenerateEmbedding");
        activity?.SetTag("value.length", value.Length);
        
        _logger.LogInformation("Generating single embedding for text of length {Length}", value.Length);

        try
        {
            var result = await _embeddingGenerator.GenerateAsync(value, options, cancellationToken);
            
            activity?.SetTag("embedding.dimensions", result.Vector.Length);
            _logger.LogInformation("Generated embedding with {Dimensions} dimensions", result.Vector.Length);
            
            return result;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Error generating single embedding");
            throw;
        }
    }
}