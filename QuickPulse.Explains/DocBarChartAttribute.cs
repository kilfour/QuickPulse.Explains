using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>
/// Adds a Mermaid XY bar chart to the generated documentation.
/// The chart data is read from a static field or property containing numeric or string-labelled points, or named ChartSeries.
/// Named series appear side by side in enumeration order. The Y-axis range is omitted unless supplied explicitly.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocBarChartAttribute(
    string dataMember,
    string title,
    string xAxis,
    string yAxis) : DocFragmentAttribute, IChart
{
    /// <summary>Reads chart data from another type and scales the vertical axis automatically.</summary>
    public DocBarChartAttribute(
        Type dataSourceType,
        string dataMember,
        string title,
        string xAxis,
        string yAxis)
        : this(dataMember, title, xAxis, yAxis)
    {
        DataSourceType = dataSourceType;
    }

    /// <summary>Reads chart data from the documentation type with explicit vertical axis bounds.</summary>
    public DocBarChartAttribute(
        string dataMember,
        string title,
        string xAxis,
        string yAxis,
        double yAxisMinimum,
        double yAxisMaximum)
        : this(dataMember, title, xAxis, yAxis)
    {
        YAxisMinimum = yAxisMinimum;
        YAxisMaximum = yAxisMaximum;
    }

    /// <summary>Reads chart data from another type with explicit vertical axis bounds.</summary>
    public DocBarChartAttribute(
        Type dataSourceType,
        string dataMember,
        string title,
        string xAxis,
        string yAxis,
        double yAxisMinimum,
        double yAxisMaximum)
        : this(dataSourceType, dataMember, title, xAxis, yAxis)
    {
        YAxisMinimum = yAxisMinimum;
        YAxisMaximum = yAxisMaximum;
    }

    /// <summary>Type declaring the data member, or null to use the documentation type.</summary>
    public Type? DataSourceType { get; }
    /// <summary>Name of the static field or property supplying numeric (x, y) pairs.</summary>
    public string DataMember { get; } = dataMember;
    /// <summary>Chart title.</summary>
    public string Title { get; } = title;
    /// <summary>Horizontal axis label.</summary>
    public string XAxis { get; } = xAxis;
    /// <summary>Vertical axis label.</summary>
    public string YAxis { get; } = yAxis;
    /// <summary>Lower bound of the vertical axis, or null for automatic scaling.</summary>
    public double? YAxisMinimum { get; }
    /// <summary>Upper bound of the vertical axis, or null for automatic scaling.</summary>
    public double? YAxisMaximum { get; }
}
