namespace QuickPulse.Explains.Monastery.Fragments;

internal record LinkFragment(string Name, string Link, string LocalLink) : Fragment, ILink
{
    internal Type? Target { get; init; }
    internal string Anchor { get; init; } = "";
}
