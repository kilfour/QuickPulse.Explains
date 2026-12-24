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
}
