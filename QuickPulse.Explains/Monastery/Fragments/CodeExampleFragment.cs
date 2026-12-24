namespace QuickPulse.Explains.Monastery.Fragments;

internal record CodeExampleFragment(
    string Name,
    string Language,
    Type? SourceType = null) : Fragment;

