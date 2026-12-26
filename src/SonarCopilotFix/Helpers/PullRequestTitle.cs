using System.Globalization;

namespace SonarCopilotFix.Helpers;

public static class PullRequestTitle
{
    private const string Template = "Fix SonarQube rule {0} ({1} issue(s))";

    // Match up to the rule key so editing or removing the count does not hide an open PR.
    private static readonly string RulePrefix = Template[..Template.IndexOf("{0}", StringComparison.Ordinal)];

    public static string Format(string ruleKey, int issueCount) =>
        string.Format(CultureInfo.InvariantCulture, Template, ruleKey, issueCount);

    public static string? ParseRuleKey(string title)
    {
        if (!title.StartsWith(RulePrefix, StringComparison.Ordinal))
        {
            return null;
        }

        string key = title[RulePrefix.Length..].Split(' ', 2)[0];
        return key.Length == 0 ? null : key;
    }
}
