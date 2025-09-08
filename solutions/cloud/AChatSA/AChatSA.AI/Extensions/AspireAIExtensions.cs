using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AChatSA.AI.Services;
using Azure.Core;
using Microsoft.Extensions.Azure;

namespace AChatSA.AI.Extensions;

public static class AspireAIExtensions
{
    public static IHostApplicationBuilder AddAChatSAAI(this IHostApplicationBuilder builder, TokenCredential credential)
    {
        var openai = builder.AddAzureOpenAIClient("openai",
            configureSettings: s => s.Credential = credential,
            configureClientBuilder: c => c.WithCredential(credential));

        openai.AddChatClient("gpt-4o-mini")
            .UseFunctionInvocation()
            .UseOpenTelemetry(configure: c =>
                c.EnableSensitiveData = builder.Environment.IsDevelopment());
        openai.AddEmbeddingGenerator("text-embedding-3-small");

        builder.Services.AddScoped<IChatService, ChatService>();
        builder.Services.AddScoped<ISuggestionService, SuggestionService>();
        builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
        builder.Services.AddHttpClient<IGitHubMcpService, GitHubMcpService>();
        builder.Services.AddScoped<IFeatureRequestService, FeatureRequestService>();

        return builder;
    }
}