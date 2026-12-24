namespace QuickPulse.Explains.Monastery.Fragments;

internal record ChartFragment(
    string Series,
    string Title,
    string XAxis,
    string YAxis,
    IReadOnlyList<string> XValues,
    IReadOnlyList<string> YValues,
    double? YAxisMinimum,
    double? YAxisMaximum) : Fragment;
