namespace QuickPulse.Explains.Tests.BookExamples.Charting;

using QuickPulse.Explains;

internal static class InvalidChartData
{
    private static ChartSeries Before => new("Before", [("One", 80), ("Two", 52)]);

    internal static ChartSeries[] Reordered => [Before, new("After", [("Two", 45), ("One", 60)])];
    internal static ChartSeries[] Short => [Before, new("After", [("One", 60)])];
    internal static ChartSeries[] Duplicates => [Before, Before];
    internal static ChartSeries[] Empty => [new("After", Array.Empty<(double, double)>())];
    internal static (double, double)[] NonFinite => [(1, double.NaN)];
    internal static object[] Mixed => [(1, 80), Before];
}

[DocFile]
[DocLineChart(typeof(InvalidChartData), nameof(InvalidChartData.Reordered), "Times", "Minute", "Milliseconds")]
internal class ReorderedChart;

[DocFile]
[DocBarChart(typeof(InvalidChartData), nameof(InvalidChartData.Short), "Times", "Minute", "Milliseconds")]
internal class ShortChart;

[DocFile]
[DocLineChart(typeof(InvalidChartData), nameof(InvalidChartData.Duplicates), "Times", "Minute", "Milliseconds")]
internal class DuplicateNamesChart;

[DocFile]
[DocBarChart(typeof(InvalidChartData), nameof(InvalidChartData.Empty), "Times", "Minute", "Milliseconds")]
internal class EmptyChart;

[DocFile]
[DocLineChart(typeof(InvalidChartData), nameof(InvalidChartData.NonFinite), "Times", "Minute", "Milliseconds")]
internal class NonFiniteChart;

[DocFile]
[DocBarChart(typeof(InvalidChartData), nameof(InvalidChartData.Mixed), "Times", "Minute", "Milliseconds")]
internal class MixedChart;
