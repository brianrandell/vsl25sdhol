using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OChatQALO.AI.Services;
using Microsoft.Extensions.AI;

namespace OChatQALO.AI.Tests;

public class BasicServiceTests
{
    [Fact]
    public void ChatService_Constructor_ShouldNotBeNull()
    {
        // Arrange
        var chatClientMock = new Mock<IChatClient>();
        var loggerMock = new Mock<ILogger<ChatService>>();

        // Act
        var chatService = new ChatService(chatClientMock.Object, loggerMock.Object);

        // Assert
        chatService.Should().NotBeNull();
    }

    [Fact]
    public void SuggestionService_Constructor_ShouldNotBeNull()
    {
        // Arrange
        var chatClientMock = new Mock<IChatClient>();
        var loggerMock = new Mock<ILogger<SuggestionService>>();

        // Act
        var suggestionService = new SuggestionService(chatClientMock.Object, loggerMock.Object);

        // Assert
        suggestionService.Should().NotBeNull();
    }

    [Fact]
    public void EmbeddingService_Constructor_ShouldNotBeNull()
    {
        // Arrange
        var embeddingGeneratorMock = new Mock<IEmbeddingGenerator<string, Embedding<float>>>();
        var loggerMock = new Mock<ILogger<EmbeddingService>>();

        // Act
        var embeddingService = new EmbeddingService(embeddingGeneratorMock.Object, loggerMock.Object);

        // Assert
        embeddingService.Should().NotBeNull();
    }

    [Fact]
    public void IChatService_Interface_ShouldHaveCorrectSignature()
    {
        // Arrange & Act
        var type = typeof(IChatService);

        // Assert
        Assert.True(type.IsInterface);
        Assert.Equal(2, type.GetMethods().Length);
    }

    [Fact]
    public void ISuggestionService_Interface_ShouldHaveCorrectSignature()
    {
        // Arrange & Act
        var type = typeof(ISuggestionService);

        // Assert
        Assert.True(type.IsInterface);
        Assert.Single(type.GetMethods());
    }

    [Fact]
    public void IEmbeddingService_Interface_ShouldHaveCorrectSignature()
    {
        // Arrange & Act
        var type = typeof(IEmbeddingService);

        // Assert
        Assert.True(type.IsInterface);
        Assert.Equal(2, type.GetMethods().Length);
    }
}