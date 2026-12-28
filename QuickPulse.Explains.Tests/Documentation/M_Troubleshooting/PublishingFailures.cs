using QuickPulse.Explains;

namespace QuickPulse.Explains.Tests.BookExamples.Failures
{
    [DocFile]
    [DocExample(typeof(ExampleSource), nameof(ExampleSource.Delay))]
    public class UnmarkedExample;

    [DocFile]
    [DocExample(typeof(ExampleSource), nameof(ExampleSource.Retry))]
    public class EmptyReplacement;

    public static class ExampleSource
    {
        public static int Delay() => 4;

        [CodeExample]
        [CodeReplace("", "retry")]
        public static string Retry() => "retry";
    }

    [DocFile]
    [DocInclude(typeof(SharedNotes))]
    public class CyclicPage;

    [DocInclude(typeof(CyclicPage))]
    public class SharedNotes;
}

namespace QuickPulse.Explains.Tests.BookExamples.Failures.Reserved
{
    [DocFile]
    public class ToC;
}
