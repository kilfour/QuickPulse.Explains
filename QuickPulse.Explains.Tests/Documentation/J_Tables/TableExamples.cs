namespace QuickPulse.Explains.Tests.BookExamples.TabularData;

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
