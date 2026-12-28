namespace QuickPulse.Explains.Tests.Documentation.H_SourceTransformations;

using QuickPulse.Explains;
using QuickPulse.Explains.Formatters;
using QuickPulse.Explains.Tests.Documentation.C_DocumentingATest;

[DocFile]
[DocExample(typeof(RetryExamples), nameof(DelayInSeconds))]
[DocExample(typeof(RetryExamples), nameof(Messages), "text")]
public class RetryExamples
{
    private const string ServiceName = "local-worker";

    [CodeExample]
    [CodeReplace("ForAttempt(3)", "ForAttempt(2)")]
    [CodeRemove(" // Third retry test case")]
    public static int DelayInSeconds()
    {
        return RetryDelay.ForAttempt(3); // Third retry test case
    }

    [CodeSnippet]
    [CodeReplace("ServiceName", "\"example-worker\"")]
    [CodeFormat(typeof(StringArrayToString))]
    public static string[] Messages => [ServiceName, "Retry scheduled"];
}
