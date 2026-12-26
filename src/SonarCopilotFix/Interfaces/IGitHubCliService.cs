namespace SonarCopilotFix.Interfaces;

public interface IGitHubCliService
{
    Task<IReadOnlySet<string>> GetOpenRuleKeysAsync(CancellationToken cancellationToken);
    Task SetupGitAuthenticationAsync(CancellationToken cancellationToken);
    Task CreatePullRequestAsync(
        IPullRequestResult pullRequestResult,
        CancellationToken cancellationToken);
}
