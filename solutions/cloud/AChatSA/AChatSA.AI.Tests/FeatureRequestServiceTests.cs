using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Moq;
using AChatSA.AI.Services;

namespace AChatSA.AI.Tests;

public class FeatureRequestServiceTests
{
    private readonly Mock<IChatService> _chatServiceMock = new();
    private readonly Mock<IGitHubMcpService> _gitHubMcpServiceMock = new();
    private readonly Mock<ILogger<FeatureRequestService>> _loggerMock = new();
    private readonly FeatureRequestService _service;

    public FeatureRequestServiceTests()
    {
        _service = new FeatureRequestService(
            _chatServiceMock.Object,
            _gitHubMcpServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public void Constructor_WithValidDependencies_ShouldNotThrow()
    {
        Assert.NotNull(_service);
    }

    [Fact]
    public async Task ProcessNaturalLanguageRequestAsync_WithEmptyInput_ShouldReturnInvalidResult()
    {
        var result = await _service.ProcessNaturalLanguageRequestAsync("");
        Assert.False(result.IsValid);
        Assert.Contains("provide more details", result.ErrorMessage ?? "");
    }

    [Fact]
    public async Task CreateGitHubIssueAsync_WithInvalidFeatureRequest_ShouldThrowArgumentException()
    {
        var invalidFeatureRequest = new FeatureRequestResult { IsValid = false, ErrorMessage = "Test error" };
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateGitHubIssueAsync(invalidFeatureRequest));
    }
}

