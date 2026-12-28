namespace QuickPulse.Explains.Tests.BookExamples.TabularData;

using QuickPulse.Explains;

[DocFile]
[DocTable(nameof(Rows))]
public class NullRowTable
{
    internal static object?[][] Rows => [[1, 80], null!];
}

[DocFile]
[DocTable(nameof(Rows))]
public class MixedRowTable
{
    internal static object[] Rows => [(1, 80), new[] { 2, 52 }];
}

[DocFile]
[DocTable(nameof(Rows))]
public class RaggedRowTable
{
    internal static int[][] Rows => [[1, 80], [2]];
}

[DocFile]
[DocTable(nameof(Rows))]
public class ScalarRowTable
{
    internal static int[] Rows => [80];
}

[DocFile]
[DocTable(nameof(Rows))]
public class EmptyArrayTable
{
    internal static int[][] Rows => [];
}

[DocFile]
[DocTable(nameof(Rows), "Minute")]
public class WrongHeaderCountTable
{
    internal static (int Minute, int Milliseconds)[] Rows => [(1, 80)];
}
