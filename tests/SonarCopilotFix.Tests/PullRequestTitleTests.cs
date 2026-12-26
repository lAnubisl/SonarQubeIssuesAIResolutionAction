using NUnit.Framework;

namespace SonarCopilotFix.Tests;

[TestFixture]
internal sealed class PullRequestTitleTests
{
    [TestCase("csharpsquid:S1", 1)]
    [TestCase("js:S100", 25)]
    public static void GeneratedTitlesRoundTrip(string key, int count)
    {
        string title = PullRequestTitle.Format(key, count);

        Assert.Equal($"Fix SonarQube rule {key} ({count} issue(s))", title);
        Assert.Equal(key, PullRequestTitle.ParseRuleKey(title));
    }

    [TestCase("Fix SonarQube rule ")]
    [TestCase("Fix SonarQube rule  (3 issue(s))")]
    [TestCase("Other js:S1")]
    public static void MissingRuleReturnsNull(string title)
    {
        Assert.True(PullRequestTitle.ParseRuleKey(title) is null);
    }
}
