namespace QuickPulse.Explains.Monastery.Fragments.Tables;

internal record FirstCellFragment(string Content, string Link, string LocalLink) : CellFragment(Content), ILink
{
    internal Type? Target { get; init; }
}

