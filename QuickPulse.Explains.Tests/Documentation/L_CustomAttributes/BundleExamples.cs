namespace QuickPulse.Explains.Tests.BookExamples.CustomAttributes;

using QuickPulse.Explains;
using QuickPulse.Explains.Tests.Documentation.C_DocumentingATest;

[DocFile]
public class BundleExamples
{
    [DocContent("The retry policy takes a one-based attempt number.")]
    [Usage("Use the retry policy to calculate a delay.")]
    [DocContent("The next example shows the call.")]
    public void ShowUsage() { }

    [DocHeader("Code-only bundle")]
    [DocExample(typeof(RetrySamples), nameof(RetrySamples.Delay))]
    public void ShowDelay() { }

    [DocumentedExample(typeof(BundleExamples), nameof(RetryMessage))]
    public static string RetryMessage() => "Retry scheduled"; // Test marker
}

public static class RetrySamples
{
    [RetrySnippet]
    [CodeReplace("ForAttempt(2)", "ForAttempt(1)")]
    public static int Delay()
    {
        return RetryDelay.ForAttempt(3); // Third retry test case
    }
}
