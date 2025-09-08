using Microsoft.Extensions.AI;

namespace OChatQALO.AI.Services;

public interface IGitHubMcpService
{
    Task<string> CreateIssueAsync(string title, string body, string[]? labels = null, CancellationToken cancellationToken = default);
    Task<string> ListIssuesAsync(string state = "open", int maxCount = 10, CancellationToken cancellationToken = default);
    Task<string> GetAvailableMcpToolsAsync(CancellationToken cancellationToken = default);
    Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<AIFunction>> GetAvailableToolsAsync(CancellationToken cancellationToken = default);
    string? GetTargetRepository();
}
