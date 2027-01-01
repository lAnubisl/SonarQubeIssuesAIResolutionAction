
namespace SonarCopilotFix.Helpers;

public sealed class StepSummaryWriter(IConfigurationHelper configurationHelper) : IStepSummaryWriter
{
    public void Write(IRunSummary runSummary)
    {
        string? path = configurationHelper.GitHubStepSummary;
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        List<string> lines =
        [
            "# SonarQube Copilot Fix",
            "",
            $"* SonarQube project: `{configurationHelper.SonarProjectKey}`",
            $"* SonarQube branch: `{configurationHelper.InputSonarBranch ?? "not specified"}`",
            $"* Issues found: `{runSummary.IssuesFound}`",
            $"* Issues selected: `{runSummary.IssuesSelected}`",
            $"* Rule groups selected: `{runSummary.RuleGroupsSelected}`",
            $"* Total effort saved: `{runSummary.TotalEffortSaved}`",
            "",
            "## Rule Group Results",
            "",
            "| Rule | Issues | Branch | Pull request |",
            "| --- | --- | --- | --- |"
        ];
        if (runSummary.PullRequestSummaries.Count == 0)
        {
            lines.Add("| n/a | n/a | n/a | no rule groups processed |");
        }
        else
        {
            foreach (IPullRequestResult result in runSummary.PullRequestSummaries)
            {
                string issues = string.Join(", ", result.IssueGroup.Issues.Select(i => i.Key).Select(key => $"`{key}`"));
                string pullRequest = string.IsNullOrWhiteSpace(result.PullRequestUrl)
                    ? "not created"
                    : result.PullRequestUrl;
                lines.Add($"| `{result.IssueGroup.RuleKey}` | {issues} | `{result.GeneratedBranch}` | {pullRequest} |");
            }
        }

        lines.AddRange(
        [
            "",
            "## Copilot Session Summary",
            ""
        ]);
        IPullRequestResult[] sessions = runSummary.PullRequestSummaries
            .Where(result => !string.IsNullOrWhiteSpace(result.CopilotSessionSummary))
            .ToArray();
        if (sessions.Length == 0)
        {
            lines.Add("```text");
            lines.Add("Not available because Copilot CLI did not write session information to stderr.");
            lines.Add("```");
        }
        else
        {
            foreach (IPullRequestResult session in sessions)
            {
                lines.Add($"### {session.IssueGroup.RuleKey}");
                lines.Add("");
                lines.Add("```text");
                lines.Add(session.CopilotSessionSummary);
                lines.Add("```");
                lines.Add("");
            }
        }

        lines.AddRange(
        [
            "",
            "## Result",
            "",
            $"* Files changed: `{runSummary.GetChangedFiles().Count}`",
            $"* Pull requests created: `{runSummary.GetPullRequestUrls().Count}`"
        ]);

        File.AppendAllText(path, string.Join(Environment.NewLine, lines) + Environment.NewLine);
    }
}
