# Tables Reference

|[◀](../I_ExternalFiles/ExternalFiles.md "External Files Reference")|[△](../ToC.md "Contents")|[▶](../K_Charts/Charts.md "Charts Reference")|
|---|---|---|

Chapter E used `DocTable` to build a linked index and to display measured response times. This reference focuses on data tables. Put `DocTable` on a class or method and name a static field or readable static property that returns an enumerable of rows. Use the overload with a source type when the member lives elsewhere, as the named tuple example does with Chapter E's tested `ResponseTimes.Samples`.  
```csharp
using QuickPulse.Explains;
using QuickPulse.Explains.Tests.BookExamples.ServiceReference.Topics;

[DocFile]
public class TableExamples
{
    [DocHeader("Record properties")]
    [DocTable(nameof(Readings))]
    public void ShowRecords() { }

    [DocHeader("Named tuples from chapter E")]
    [DocTable(typeof(ResponseTimes), nameof(ResponseTimes.Samples))]
    public void ShowNamedTuples() { }

    [DocHeader("Unnamed tuples")]
    [DocTable(nameof(UnnamedReadings))]
    public void ShowUnnamedTuples() { }

    [DocHeader("Arrays with explicit headers")]
    [DocTable(nameof(ArrayReadings), "Minute", "Elapsed (ms)", NullValue = "—")]
    public void ShowArrays() { }

    [DocHeader("Empty records")]
    [DocTable(nameof(NoReadings))]
    public void ShowEmptyRecords() { }

    [DocHeader("Empty arrays with explicit headers")]
    [DocTable(nameof(NoArrayReadings), "Minute", "Elapsed (ms)")]
    public void ShowEmptyArrays() { }

    private record Reading(int Minute, int? ElapsedMilliseconds);

    private static Reading[] Readings => [new(1, 80), new(2, null)];
    private static (int, int)[] UnnamedReadings => [(1, 80)];
    private static object?[][] ArrayReadings => [[1, 80], [2, null]];
    private static Reading[] NoReadings => [];
    private static object?[][] NoArrayReadings => [];
}
```
## Row shapes and headings
- Records, anonymous objects, and other objects with public readable instance properties use those properties as columns. Explains splits names such as `ElapsedMilliseconds` into words.
- Named value tuples use the names declared on the data member. Unnamed tuples and one-dimensional arrays use `Column 1`, `Column 2`, and so on.
- Explicit headers replace the inferred names in column order. Supply one non-empty, unique header per column. Numeric columns are right-aligned.  
## Null cells and empty sequences
A null cell displays `null` by default. Set `NullValue` to override it, as the array example does with an em dash. A null row is invalid.

An empty sequence can still produce headers when its declared element type supplies the schema, as an empty record sequence does. For empty array rows or an untyped sequence, supply explicit headers so Explains knows the table width.

Publishing `TableExamples` with `Explain.OnlyThis` produces:  
```markdown
# Table Examples
## Record properties

| Minute | Elapsed Milliseconds |
|---:|---:|
| 1 | 80 |
| 2 | null |

## Named tuples from chapter E

| Minute | Milliseconds |
|---:|---:|
| 1 | 80 |
| 2 | 52 |
| 3 | 64 |

## Unnamed tuples

| Column 1 | Column 2 |
|---:|---:|
| 1 | 80 |

## Arrays with explicit headers

| Minute | Elapsed (ms) |
|---:|---:|
| 1 | 80 |
| 2 | — |

## Empty records

| Minute | Elapsed Milliseconds |
|---:|---:|

## Empty arrays with explicit headers

| Minute | Elapsed (ms) |
|---|---|
```
## Invalid rows and headers
Rows must have the same runtime type and column count. Use a supported row shape for each item. For example, an `int[]` can be a row inside an enumerable, while an enumerable of individual integers supplies scalar rows and fails.

The following compiled fixtures fail when published. `InvalidOperationException` names the source member and, for invalid rows, gives the one-based row number. Header errors identify the missing schema or the expected column count.  
```csharp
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
```

|[◀](../I_ExternalFiles/ExternalFiles.md "External Files Reference")|[△](../ToC.md "Contents")|[▶](../K_Charts/Charts.md "Charts Reference")|
|---|---|---|

