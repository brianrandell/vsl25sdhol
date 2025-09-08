using FluentAssertions;
using AChatSA.DataIngestion;

namespace AChatSA.DataIngestion.Tests;

public class BasicTests
{
    [Fact]
    public void IngestedDocument_Constructor_ShouldSetProperties()
    {
        var document = new IngestedDocument
        {
            Key = Guid.NewGuid().ToString(),
            SourceId = "test-source",
            DocumentId = "test-document.pdf",
            DocumentVersion = "v1.0"
        };

        document.Key.Should().NotBeNullOrEmpty();
        document.SourceId.Should().Be("test-source");
        document.DocumentId.Should().Be("test-document.pdf");
        document.DocumentVersion.Should().Be("v1.0");
    }

    [Fact]
    public void IngestedChunk_Constructor_ShouldSetProperties()
    {
        var chunk = new IngestedChunk
        {
            Key = Guid.NewGuid().ToString(),
            DocumentId = "test-document.pdf",
            PageNumber = 5,
            Text = "This is sample text content."
        };

        chunk.Key.Should().NotBeNullOrEmpty();
        chunk.DocumentId.Should().Be("test-document.pdf");
        chunk.PageNumber.Should().Be(5);
        chunk.Text.Should().Be("This is sample text content.");
    }

    [Fact]
    public void PDFDirectorySource_SourceFileId_ShouldReturnFileName()
    {
        var filePath = "/path/to/document.pdf";
        var result = PDFDirectorySource.SourceFileId(filePath);
        result.Should().Be("document.pdf");
    }

    [Fact]
    public void PDFDirectorySource_SourceId_ShouldContainDirectoryPath()
    {
        var testDirectory = "/test/directory";
        var source = new PDFDirectorySource(testDirectory);
        source.SourceId.Should().Contain(testDirectory);
        source.SourceId.Should().StartWith("PDFDirectorySource:");
    }
}

