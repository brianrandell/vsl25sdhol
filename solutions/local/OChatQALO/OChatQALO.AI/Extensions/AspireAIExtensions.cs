using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using OChatQALO.AI.Services;

namespace OChatQALO.AI.Extensions;

public static class AspireAIExtensions
{
    public static IHostApplicationBuilder AddOChatQALOAI(this IHostApplicationBuilder builder)
    {
        // Add Ollama clients with Aspire integration
        builder.AddOllamaApiClient("chat", settings =>
        {
            settings.Endpoint = new Uri(builder.Configuration["Ollama:Endpoint"]!);
            settings.SelectedModel = builder.Configuration["Ollama:ChatModel"]!;
        }).AddChatClient()
          .UseFunctionInvocation();

        builder.AddOllamaApiClient("embeddings", settings =>
        {
            settings.Endpoint = new Uri(builder.Configuration["Ollama:Endpoint"]!);
            settings.SelectedModel = builder.Configuration["Ollama:EmbeddingsModel"]!;
        }).AddEmbeddingGenerator();

        // Register AI services
        builder.Services.AddScoped<IChatService, ChatService>();
        builder.Services.AddScoped<ISuggestionService, SuggestionService>();
        builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
        
        // Register GitHub MCP services
        builder.Services.AddHttpClient<IGitHubMcpService, GitHubMcpService>();
        builder.Services.AddScoped<IFeatureRequestService, FeatureRequestService>();

        // Add health checks for Ollama
        builder.Services.AddHealthChecks()
            .AddCheck<OllamaHealthCheck>("ollama", tags: ["ollama", "ai"]);

        return builder;
    }
}

public class OllamaHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public OllamaHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var endpoint = _configuration["Ollama:Endpoint"];
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(5);
            
            var response = await client.GetAsync($"{endpoint}/api/tags", cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                return HealthCheckResult.Healthy("Ollama is responding");
            }
            
            return HealthCheckResult.Unhealthy($"Ollama returned status code: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy($"Ollama health check failed: {ex.Message}", ex);
        }
    }
}