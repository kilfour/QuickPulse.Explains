using QuickPulse.Explains.Tests.BookExamples.Charting;

namespace QuickPulse.Explains.Tests.Documentation.K_Charts;

[DocFile]
[DocFileHeader("Charts Reference")]
[DocContent("""
Chapter E charted a single set of response times. This example reuses those measurements as the **Before** series and adds an **After** series for comparison. Both charts use the same measurements, with numeric X values in the line chart and category labels in the bar chart.
""")]
[DocCodeFile("ChartExamples.cs", "csharp", skipLines: 2)]
[DocHeader("Choose a data source and axis bounds")]
[DocContent("""
Apply `DocLineChart` or `DocBarChart` to a class or method and name a static field or readable static property. Use the overload that takes a source type when the member lives elsewhere. A sequence of `(x, y)` tuples makes a single series, as in Chapter E. For multiple series, return `ChartSeries` instances. The constructors accept either numeric X values or string labels, with numeric Y values.

Each series needs a unique, non-empty name and the same X values in the same order. Mermaid spaces the X values equally, so numeric labels identify points without changing the distance between them.

Pass `yAxisMinimum` and `yAxisMaximum` together to set the vertical scale. The line chart uses 0 to 100 milliseconds for both series. The bar chart omits the bounds so Mermaid chooses the range. Each category gets a slot per series, such as `Minute 1/1` and `Minute 1/2`. The key beneath the bar chart maps the numbered suffixes to the series names.

Publishing `ChartExamples` with `Explain.OnlyThis` produces the Mermaid below. Use a Mermaid-capable Markdown viewer to render the charts. Named line legends depend on the viewer's Mermaid version.
""")]
[DocCodeFile("ChartExamples.expected.md", "markdown")]
[DocHeader("Invalid chart data")]
[DocContent("""
Publishing throws `InvalidOperationException` when the data has mismatched X values, different series lengths, duplicate names, empty series, or non-finite numeric values. A source must also use one input shape consistently: either tuples or named series. The following compiled examples exercise those failures:
""")]
[DocCodeFile("InvalidCharts.cs", "csharp", skipLines: 2)]
public class Charts
{
    [Fact]
    public void Publishes_the_mermaid_shown_in_the_book() =>
        PublishedExample.AssertMarkdown(Explain.OnlyThis<ChartExamples>, "ChartExamples.expected.md");

    [Fact]
    public void Invalid_series_report_the_source_and_series_problem()
    {
        AssertChartError<ReorderedChart>(nameof(InvalidChartData.Reordered),
            "series 'After', point 1 expected X 'One', got 'Two'");
        AssertChartError<ShortChart>(nameof(InvalidChartData.Short),
            "series 'After' has 1 points, expected 2");
        AssertChartError<DuplicateNamesChart>(nameof(InvalidChartData.Duplicates),
            "requires unique non-empty series names. Got 'Before'");
        AssertChartError<EmptyChart>(nameof(InvalidChartData.Empty), "series 'After' has no points");
    }

    [Fact]
    public void Invalid_points_report_the_source_and_point_problem()
    {
        AssertChartError<NonFiniteChart>(nameof(InvalidChartData.NonFinite), "point 1 Y must be a finite number");
        AssertChartError<MixedChart>(nameof(InvalidChartData.Mixed), "cannot mix tuples and ChartSeries");
    }

    private static void AssertChartError<T>(string member, string problem)
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => PublishedExample.ReadMarkdown(Explain.OnlyThis<T>));
        Assert.Contains($"Chart data member '{typeof(InvalidChartData).FullName}.{member}'", exception.Message);
        Assert.Contains(problem, exception.Message);
    }
}
