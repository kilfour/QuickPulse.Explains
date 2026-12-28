# Charts Reference

|[◀](../J_Tables/Tables.md "Tables Reference")|[△](../ToC.md "Contents")|[▶](../L_CustomAttributes/CustomAttributes.md "Custom Attributes Reference")|
|---|---|---|

Chapter E charted a single set of response times. This example reuses those measurements as the **Before** series and adds an **After** series for comparison. Both charts use the same measurements, with numeric X values in the line chart and category labels in the bar chart.  
```csharp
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
```
## Choose a data source and axis bounds
Apply `DocLineChart` or `DocBarChart` to a class or method and name a static field or readable static property. Use the overload that takes a source type when the member lives elsewhere. A sequence of `(x, y)` tuples makes a single series, as in Chapter E. For multiple series, return `ChartSeries` instances. The constructors accept either numeric X values or string labels, with numeric Y values.

Each series needs a unique, non-empty name and the same X values in the same order. Mermaid spaces the X values equally, so numeric labels identify points without changing the distance between them.

Pass `yAxisMinimum` and `yAxisMaximum` together to set the vertical scale. The line chart uses 0 to 100 milliseconds for both series. The bar chart omits the bounds so Mermaid chooses the range. Each category gets a slot per series, such as `Minute 1/1` and `Minute 1/2`. The key beneath the bar chart maps the numbered suffixes to the series names.

Publishing `ChartExamples` with `Explain.OnlyThis` produces the Mermaid below. Use a Mermaid-capable Markdown viewer to render the charts. Named line legends depend on the viewer's Mermaid version.  
````markdown
# Chart Examples
## Line chart with a fixed range
```mermaid
xychart-beta
    title "Response times before and after"
    x-axis "Minute" [1, 2, 3]
    y-axis "Milliseconds" 0 --> 100
    line "Before" [80, 52, 64]
    line "After" [60, 45, 50]
```
## Bar chart with automatic bounds
```mermaid
xychart-beta
    title "Response times before and after"
    x-axis "Minute / series" ["Minute 1/1", "Minute 1/2", "Minute 2/1", "Minute 2/2", "Minute 3/1", "Minute 3/2"]
    y-axis "Milliseconds"
    bar [80, 60, 52, 45, 64, 50]
```

**/1** Before · **/2** After
````
## Invalid chart data
Publishing throws `InvalidOperationException` when the data has mismatched X values, different series lengths, duplicate names, empty series, or non-finite numeric values. A source must also use one input shape consistently: either tuples or named series. The following compiled examples exercise those failures:  
```csharp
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
```

|[◀](../J_Tables/Tables.md "Tables Reference")|[△](../ToC.md "Contents")|[▶](../L_CustomAttributes/CustomAttributes.md "Custom Attributes Reference")|
|---|---|---|

