using System.Collections;

namespace QuickPulse.Explains;

/// <summary>A named series in a DocLineChart or DocBarChart. All series must share the same ordered X values.</summary>
public sealed class ChartSeries
{
    /// <summary>Creates a series with categorical labels.</summary>
    public ChartSeries(string name, IEnumerable<(string Label, double Value)> points)
        => (Name, Points) = (name, points);

    /// <summary>Creates a series with numeric labels.</summary>
    public ChartSeries(string name, IEnumerable<(double X, double Y)> points)
        => (Name, Points) = (name, points);

    /// <summary>The name shown in the chart legend.</summary>
    public string Name { get; }
    internal IEnumerable Points { get; }
}
