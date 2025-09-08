using FluentAssertions;
using OChatQALO.DataIngestion;

namespace OChatQALO.DataIngestion.Tests;

public class BasicTests
{
    [Fact]
    public void IngestedDocument_Constructor_ShouldSetProperties()
    {
        // Arrange & Act
        var document = new IngestedDocument
        {
            Key = Guid.NewGuid(),
            SourceId = "test-source",
            DocumentId = "test-document.pdf",
            DocumentVersion = "v1.0"
        };

        // Assert
        document.Key.Should().NotBeEmpty();
        document.SourceId.Should().Be("test-source");
        document.DocumentId.Should().Be("test-document.pdf");
        document.DocumentVersion.Should().Be("v1.0");
    }

    [Fact]
    public void IngestedChunk_Constructor_ShouldSetProperties()
    {
        // Arrange & Act
        var chunk = new IngestedChunk
        {
            Key = Guid.NewGuid(),
            DocumentId = "test-document.pdf",
            PageNumber = 5,
            Text = "This is sample text content."
        };

        // Assert
        chunk.Key.Should().NotBeEmpty();
        chunk.DocumentId.Should().Be("test-document.pdf");
        chunk.PageNumber.Should().Be(5);
        chunk.Text.Should().Be("This is sample text content.");
    }

    [Fact]
    public void PDFDirectorySource_SourceFileId_ShouldReturnFileName()
    {
        // Arrange
        var filePath = "/path/to/document.pdf";
        
        // Act
        var result = PDFDirectorySource.SourceFileId(filePath);
        
        // Assert
        result.Should().Be("document.pdf");
    }

    [Fact]
    public void PDFDirectorySource_SourceId_ShouldContainDirectoryPath()
    {
        // Arrange
        var testDirectory = "/test/directory";
        var source = new PDFDirectorySource(testDirectory);
        
        // Act & Assert
        source.SourceId.Should().Contain(testDirectory);
        source.SourceId.Should().StartWith("PDFDirectorySource:");
    }
}