using System.Text.Json;

namespace OChatQALO.Web.Models;

public class GitHubPreviewData
{
    public bool Success { get; set; }
    public bool Preview { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string[]? Labels { get; set; }
    public string? Priority { get; set; }
    public string? Category { get; set; }
    public string? IssueUrl { get; set; }

    public static GitHubPreviewData? ParseFromJson(string jsonResponse)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            
            return JsonSerializer.Deserialize<GitHubPreviewData>(jsonResponse, options);
        }
        catch
        {
            return null;
        }
    }
}