using FluentAssertions;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Moq;
using AChatSA.AI.Services;

namespace AChatSA.AI.Tests;

public class BasicServiceTests
{
    [Fact]
    public void ChatService_Constructor_ShouldNotBeNull()
    {
        var chatClientMock = new Mock<IChatClient>();
        var loggerMock = new Mock<ILogger<ChatService>>();
        var chatService = new ChatService(chatClientMock.Object, loggerMock.Object);
        chatService.Should().NotBeNull();
    }

    [Fact]
    public void SuggestionService_Constructor_ShouldNotBeNull()
    {
        var chatClientMock = new Mock<IChatClient>();
        var loggerMock = new Mock<ILogger<SuggestionService>>();
        var suggestionService = new SuggestionService(chatClientMock.Object, loggerMock.Object);
        suggestionService.Should().NotBeNull();
    }

    [Fact]
    public void EmbeddingService_Constructor_ShouldNotBeNull()
    {
        var embeddingGeneratorMock = new Mock<IEmbeddingGenerator<string, Embedding<float>>>();
        var loggerMock = new Mock<ILogger<EmbeddingService>>();
        var embeddingService = new EmbeddingService(embeddingGeneratorMock.Object, loggerMock.Object);
        embeddingService.Should().NotBeNull();
    }

    [Fact]
    public void IChatService_Interface_ShouldHaveCorrectSignature()
    {
        var type = typeof(IChatService);
        Assert.True(type.IsInterface);
        Assert.Equal(2, type.GetMethods().Length);
    }

    [Fact]
    public void ISuggestionService_Interface_ShouldHaveCorrectSignature()
    {
        var type = typeof(ISuggestionService);
        Assert.True(type.IsInterface);
        Assert.Single(type.GetMethods());
    }

    [Fact]
    public void IEmbeddingService_Interface_ShouldHaveCorrectSignature()
    {
        var type = typeof(IEmbeddingService);
        Assert.True(type.IsInterface);
        Assert.Equal(2, type.GetMethods().Length);
    }
}

