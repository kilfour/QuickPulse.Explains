using System.Globalization;
using QuickPulse.Explains.Abstractions;
using QuickPulse.Explains.Monastery.Writings;
using QuickPulse.Arteries;
using QuickPulse.Explains.Monastery;

namespace QuickPulse.Explains.Tests.Charts;

public class DocLineChartTests
{
    [Fact]
    public void Method_chart_preserves_external_field_order_and_omits_unspecified_bounds()
    {
        var collector = Collect.ValuesOf<string>();
        TheScribe.GetArtery = _ => collector;
        Explain.OnlyThis<Report>("ignored.md");

        Assert.Contains("    title \"Input #38; output\"", collector.Values);
        Assert.Contains("    x-axis \"Step\" [3, 1, 2]", collector.Values);
        Assert.Contains("    y-axis \"Value\"", collector.Values);
        Assert.Contains("    line [2.5, 0, -1]", collector.Values);
        Assert.DoesNotContain(collector.Values, line => line.Contains("DocLineChart"));
    }

    private static readonly (int, double)[] Samples = [(3, 2.5), (1, 0), (2, -1)];

    [DocFile]
    [DocExample(typeof(Report), nameof(Report.Trend))]
    private class Report
    {
        [CodeExample]
        [DocLineChart(typeof(DocLineChartTests), nameof(Samples), "Input & output", "Step", "Value")]
        public void Trend() { }
    }

    private static class External
    {
        internal static ChartSeries[] Curves =>
        [
            new("A & B", [(2.5, 1.25), (1, 0)]),
            new("Net \"flow\"", [(2.5, -2), (1, 7.5)])
        ];
    }

    [Fact]
    public void External_numeric_series_share_bounds_and_escape_names_in_each_legend()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
            var lines = Render(new DocLineChartAttribute(typeof(External), nameof(External.Curves), "Net", "X", "Y", -2.5, 8.5));
            Assert.Contains("    x-axis \"X\" [2.5, 1]", lines);
            Assert.Contains("    y-axis \"Y\" -2.5 --> 8.5", lines);
            Assert.Equal(["    line \"A #38; B\" [1.25, 0]", "    line \"Net #34;flow#34;\" [-2, 7.5]"],
                lines.Where(line => line.StartsWith("    line ")));
            var bars = Render(new DocBarChartAttribute(typeof(External), nameof(External.Curves), "Net", "X", "Y", -2.5, 8.5));
            Assert.Contains("    x-axis \"X\" [\"2.5/1\", \"2.5/2\", \"1/1\", \"1/2\"]", bars);
            Assert.Contains("    y-axis \"Y\" -2.5 --> 8.5", bars);
            Assert.Contains("    bar [1.25, -2, 0, 7.5]", bars);
            Assert.Contains("**/1** A \\& B · **/2** Net \\\"flow\\\"", bars);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    private static readonly (string, decimal)[] Days =
        [("Monday", 2.5m), ("A, \"B\"\r\n<#>&", 1m)];

    [Fact]
    public void Single_series_charts_quote_categories_and_escape_special_characters()
    {
        var lines = Render(new DocLineChartAttribute(nameof(Days), "Days", "Day", "kW"));
        Assert.Contains("    x-axis \"Day\" [\"Monday\", \"A, #34;B#34; #60;#35;#62;#38;\"]", lines);
        Assert.Contains("    line [2.5, 1]", lines);
        var bars = Render(new DocBarChartAttribute(nameof(Days), "Days", "Day", "kW"));
        Assert.Equal(lines.Select(line => line.Replace("    line [", "    bar [")), bars);
    }

    private static ChartSeries First => new("First", [("January", 1), ("February", 2)]);
    private static readonly ChartSeries[] Tied = [First, new("Second", [("January", 1), ("February", 2)])];

    [Fact]
    public void Equal_bars_have_distinct_slots_on_one_automatic_scale()
    {
        var bars = Render(new DocBarChartAttribute(nameof(Tied), "Ties", "Month", "Units"));
        Assert.Contains("    x-axis \"Month\" [\"January/1\", \"January/2\", \"February/1\", \"February/2\"]", bars);
        Assert.Contains("    y-axis \"Units\"", bars);
        Assert.Equal("    bar [1, 1, 2, 2]", Assert.Single(bars, line => line.StartsWith("    bar ")));
        Assert.Contains("**/1** First · **/2** Second", bars);
    }

    private static ChartSeries[] Reordered => [First, new("Second", [("February", 2), ("January", 1)])];
    private static ChartSeries[] Short => [First, new("Second", [("January", 1)])];
    private static ChartSeries[] Duplicate => [First, First];
    private static object[] Mixed => [First, (1, 2)];
    private static object[] Invalid => [(1, double.NaN)];
    private static int Scalar => 1;
    private static object[] Empty => [];
    private static object[] WrongShape => [(1, 2, 3)];

    [Theory]
    [InlineData(nameof(Reordered), "series 'Second', point 1 expected X 'January', got 'February'")]
    [InlineData(nameof(Short), "expected 2")]
    [InlineData(nameof(Duplicate), "unique")]
    [InlineData(nameof(Mixed), "expected a ChartSeries")]
    [InlineData(nameof(Invalid), "finite number")]
    [InlineData(nameof(Scalar), "enumerable")]
    [InlineData(nameof(Empty), "no points")]
    [InlineData(nameof(WrongShape), "(x, y) tuple")]
    [InlineData("Missing", "not found")]
    public void Diagnostics_identify_member_and_problem(string member, string problem)
    {
        var error = Assert.Throws<InvalidOperationException>(() => Render(new DocLineChartAttribute(member, "Chart", "X", "Y")));
        var barError = Assert.Throws<InvalidOperationException>(() => Render(new DocBarChartAttribute(member, "Chart", "X", "Y")));
        Assert.Equal(error.Message, barError.Message);
        Assert.Contains(member, error.Message);
        Assert.Contains(problem, error.Message);
    }

    private static string[] Render(DocFragmentAttribute attribute)
    {
        var collector = Collect.ValuesOf<string>();
        TheScribe.GetArtery = _ => collector;
        var fragment = TheArchivist.ToFragment(attribute, typeof(Report), typeof(DocLineChartTests));
        var explanation = new Explanation("Chart", [fragment]);
        TheScribe.Print("ignored.md", new Book([new Page(explanation, "Chart.md")], [], []));
        return [.. collector.Values];
    }
}
