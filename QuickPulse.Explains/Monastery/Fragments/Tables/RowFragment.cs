namespace QuickPulse.Explains.Monastery.Fragments.Tables;

internal record RowFragment(FirstCellFragment FirstCell, IEnumerable<CellFragment> Cells) : Fragment;

