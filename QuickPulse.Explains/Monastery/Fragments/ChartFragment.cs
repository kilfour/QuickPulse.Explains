namespace QuickPulse.Explains.Monastery.Fragments;

internal record ChartFragment(
    string PlotType,
    string Title,
    string XAxis,
    string YAxis,
    IReadOnlyList<ChartLabel> XValues,
    IReadOnlyList<ChartPlot> Plots,
    double? YAxisMinimum,
    double? YAxisMaximum) : Fragment;

internal record ChartLabel(string Value, bool IsText);
internal record ChartPlot(string? Name, IReadOnlyList<string> Values);
