namespace QuickPulse.Explains.Monastery.Fragments.Tables;

internal record TableFragment(IEnumerable<string> Headers, IEnumerable<RowFragment> Body) : Fragment;

