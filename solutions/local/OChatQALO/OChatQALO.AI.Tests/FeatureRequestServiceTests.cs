using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Moq;
using OChatQALO.AI.Services;

namespace OChatQALO.AI.Tests;

public class FeatureRequestServiceTests
{
    private readonly Mock<IChatService> _chatServiceMock;
    private readonly Mock<IGitHubMcpService> _gitHubMcpServiceMock;
    private readonly Mock<ILogger<FeatureRequestService>> _loggerMock;
    private readonly FeatureRequestService _service;

    public FeatureRequestServiceTests()
    {
        _chatServiceMock = new Mock<IChatService>();
        _gitHubMcpServiceMock = new Mock<IGitHubMcpService>();
        _loggerMock = new Mock<ILogger<FeatureRequestService>>();
        
        _service = new FeatureRequestService(
            _chatServiceMock.Object,
            _gitHubMcpServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public void Constructor_WithValidDependencies_ShouldNotThrow()
    {
        // Act & Assert
        Assert.NotNull(_service);
    }

    [Fact]
    public async Task ProcessNaturalLanguageRequestAsync_WithEmptyInput_ShouldReturnInvalidResult()
    {
        // Act
        var result = await _service.ProcessNaturalLanguageRequestAsync("");

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("provide more details", result.ErrorMessage ?? "");
    }

    [Fact]
    public async Task ProcessNaturalLanguageRequestAsync_WithValidInput_ShouldCallChatService()
    {
        // Arrange
        var userInput = "Add a dark mode toggle to the application";
        var mockResponse = new ChatResponse
        {
            Messages = new List<ChatMessage>
            {
                new(ChatRole.Assistant, @"{
                    ""title"": ""Add dark mode toggle"",
                    ""description"": ""## User Story\n\nAs a user, I want a dark mode toggle so that I can use the app in low-light conditions."",
                    ""labels"": [""enhancement"", ""ui/ux""],
                    ""priority"": ""Medium"",
                    ""category"": ""Feature"",
                    ""isValid"": true,
                    ""errorMessage"": null
                }")
            }
        };

        _chatServiceMock.Setup(x => x.GetResponseAsync(
                It.IsAny<IReadOnlyList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockResponse);

        // Act
        var result = await _service.ProcessNaturalLanguageRequestAsync(userInput);

        // Assert
        _chatServiceMock.Verify(x => x.GetResponseAsync(
            It.IsAny<IReadOnlyList<ChatMessage>>(),
            It.IsAny<ChatOptions>(),
            It.IsAny<CancellationToken>()), Times.Once);
        
        Assert.True(result.IsValid);
        Assert.Equal("Add dark mode toggle", result.Title);
        Assert.Contains("enhancement", result.Labels);
    }

    [Fact]
    public async Task CreateGitHubIssueAsync_WithInvalidFeatureRequest_ShouldThrowArgumentException()
    {
        // Arrange
        var invalidFeatureRequest = new FeatureRequestResult
        {
            IsValid = false,
            ErrorMessage = "Test error"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CreateGitHubIssueAsync(invalidFeatureRequest));
    }

    [Fact]
    public async Task CreateGitHubIssueAsync_WithValidFeatureRequest_ShouldCallGitHubService()
    {
        // Arrange
        var validFeatureRequest = new FeatureRequestResult
        {
            IsValid = true,
            Title = "Test Feature",
            Description = "Test Description",
            Labels = new[] { "enhancement" }
        };

        var expectedIssueUrl = "https://github.com/owner/repo/issues/123";
        
        _gitHubMcpServiceMock.Setup(x => x.CreateIssueAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string[]>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedIssueUrl);

        // Act
        var result = await _service.CreateGitHubIssueAsync(validFeatureRequest);

        // Assert
        _gitHubMcpServiceMock.Verify(x => x.CreateIssueAsync(
            validFeatureRequest.Title,
            validFeatureRequest.Description,
            validFeatureRequest.Labels,
            It.IsAny<CancellationToken>()), Times.Once);
        
        Assert.Equal(expectedIssueUrl, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task ProcessNaturalLanguageRequestAsync_WithInvalidInput_ShouldReturnInvalidResult(string? input)
    {
        // Act
        var result = await _service.ProcessNaturalLanguageRequestAsync(input ?? "");

        // Assert
        Assert.False(result.IsValid);
        Assert.NotNull(result.ErrorMessage);
    }

    [Fact]
    public async Task ProcessNaturalLanguageRequestAsync_WhenChatServiceThrows_ShouldReturnInvalidResult()
    {
        // Arrange
        var userInput = "Test input";
        _chatServiceMock.Setup(x => x.GetResponseAsync(
                It.IsAny<IReadOnlyList<ChatMessage>>(),
                It.IsAny<ChatOptions>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Chat service error"));

        // Act
        var result = await _service.ProcessNaturalLanguageRequestAsync(userInput);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Chat service error", result.ErrorMessage ?? "");
    }
}