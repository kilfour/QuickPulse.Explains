namespace QuickPulse.Explains.Tests.Details.Book;

[DocFile]
[DocLink(typeof(Second))]
[DocDetails("Data")]
[DocContent("See [Second].")]
[DocExample(typeof(SampleCode), nameof(SampleCode.Sample))]
[DocCodeFile("DetailsBook.cs", "csharp", numberOfLines: 1)]
[DocTable(nameof(Points))]
[DocLineChart(nameof(Points), "Trend", "Time", "Value")]
[DocBarChart(nameof(Points), "Bars", "Time", "Value")]
[DocInclude(typeof(Extra), noHeader: true)]
internal class First
{
    private static (int Time, int Value)[] Points => [(1, 3), (2, 5)];
}

[DocContent("Included")]
internal class Extra;

internal class SampleCode
{
    [CodeExample]
    [DocDetails("Sample")]
    [DocEndDetails]
    public void Sample() { }
}

[DocFile]
[DocDetails("More data")]
[DocContent("End")]
internal class Second;
