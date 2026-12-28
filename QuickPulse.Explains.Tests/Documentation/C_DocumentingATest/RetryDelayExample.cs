namespace QuickPulse.Explains.Tests.Documentation.C_DocumentingATest;

using QuickPulse.Explains;
using Xunit;

[DocExample(typeof(RetryDelay))]
public class RetryDelayExample
{
    private const string ExpectedResult = "4 seconds";

    [Fact]
    [DocExample(typeof(RetryDelayExample), nameof(ThirdRetry))]
    [DocCode(ExpectedResult, "text")]
    public void The_third_retry_waits_four_seconds() =>
        Assert.Equal(ExpectedResult, ThirdRetry());

    [CodeSnippet]
    private static string ThirdRetry()
    {
        var delay = RetryDelay.ForAttempt(3);
        return $"{delay} seconds";
    }
}

[CodeExample]
public static class RetryDelay
{
    public static int ForAttempt(int attempt) => 1 << (attempt - 1);
}
