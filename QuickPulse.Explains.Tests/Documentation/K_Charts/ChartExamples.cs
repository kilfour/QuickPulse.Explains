namespace QuickPulse.Explains.Tests.BookExamples.Charting;

using QuickPulse.Explains;
using QuickPulse.Explains.Tests.BookExamples.ServiceReference.Topics;

[DocFile]
public class ChartExamples
{
    [DocHeader("Line chart with a fixed range")]
    [DocLineChart(nameof(NumericSeries), "Response times before and after", "Minute", "Milliseconds",
        yAxisMinimum: 0, yAxisMaximum: 100)]
    public void ShowTrends() { }

    [DocHeader("Bar chart with automatic bounds")]
    [DocBarChart(nameof(CategoricalSeries), "Response times before and after", "Minute / series", "Milliseconds")]
    public void CompareMinutes() { }

    private static readonly (int Minute, int Milliseconds)[] After = [(1, 60), (2, 45), (3, 50)];

    private static ChartSeries[] NumericSeries =>
        [Numeric("Before", ResponseTimes.Samples), Numeric("After", After)];

    private static ChartSeries[] CategoricalSeries =>
        [Categorical("Before", ResponseTimes.Samples), Categorical("After", After)];

    private static ChartSeries Numeric(string name, IEnumerable<(int Minute, int Milliseconds)> samples) =>
        new(name, samples.Select(sample => ((double)sample.Minute, (double)sample.Milliseconds)));

    private static ChartSeries Categorical(string name, IEnumerable<(int Minute, int Milliseconds)> samples) =>
        new(name, samples.Select(sample => ($"Minute {sample.Minute}", (double)sample.Milliseconds)));
}
