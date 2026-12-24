namespace QuickPulse.Explains.Abstractions;

internal interface IChart
{
    Type? DataSourceType { get; }
    string DataMember { get; }
    string Title { get; }
    string XAxis { get; }
    string YAxis { get; }
    double? YAxisMinimum { get; }
    double? YAxisMaximum { get; }
}
