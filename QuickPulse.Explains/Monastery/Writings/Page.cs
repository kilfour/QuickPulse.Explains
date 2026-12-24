namespace QuickPulse.Explains.Monastery.Writings;

internal record Page(Explanation Explanation, string Path)
{
    internal Type? SourceType { get; init; }
}
