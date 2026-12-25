using System.Globalization;
using QuickPulse.Arteries;
using QuickPulse.Explains.Monastery;

namespace QuickPulse.Explains.Tests.Tables;

public class DocTableTests
{
    private static DataTableFragment Read(string name, params string[] headers) =>
        Assert.IsType<DataTableFragment>(TheArchivist.ToFragment(
            new DocTableAttribute(name, headers), typeof(DocTableTests), typeof(DocTableTests)));

    private record Reading(string UTC, decimal? ActualInjectionLimit, int MSOLCoverage, double MsolCoveragePenalty);
    private static Reading[] Records => [new("10:00", null, 2, 0.1234567890123456)];
    private static Reading[] Empty => [];
    private static object[] Unknown => [];

    [Fact]
    public void Records_preserve_order_acronyms_precision_and_nullable_alignment()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            var table = Read(nameof(Records));
            Assert.Equal(["UTC", "Actual Injection Limit", "MSOL Coverage", "Msol Coverage Penalty"], table.Headers);
            Assert.Equal([false, true, true, true], table.Numeric);
            Assert.Equal(["10:00", "null", "2", "0.1234567890123456"], Assert.Single(table.Rows));
            var empty = Read(nameof(Empty));
            Assert.Empty(empty.Rows);
            Assert.Equal(table.Headers, empty.Headers);
            Assert.Equal(table.Numeric, empty.Numeric);
            Assert.Empty(Read(nameof(Unknown), "A").Rows);
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }

    private class Example
    {
        public DayOfWeek Day => DayOfWeek.Monday;
        public static string Ignored => "";
        public int this[int index] => index;
        public int WriteOnly { private get; set; }
        public bool IsOpen => false;
    }

    private static Example[] Classes => [new()];
    private static readonly (string UTC, int BelowZero)[] Points = [("a", 3), ("b", 1)];
    private static IEnumerable<(int, string)> Unnamed => [(1, "x")];
    private static object[] Erased => [(UTC: "a", Count: 3)];
    private static object?[][] Arrays => [[2, null], [1, "a"]];

    [Fact]
    public void Only_public_readable_instance_properties_are_used()
    {
        var table = Read(nameof(Classes));
        Assert.Equal(["Day", "Is Open"], table.Headers);
        Assert.Equal(["Monday", "false"], Assert.Single(table.Rows));
        Assert.Equal([false, false], table.Numeric);
    }

    [Fact]
    public void Tuple_names_come_from_declared_metadata()
    {
        Assert.Equal(["UTC", "Below Zero"], Read(nameof(Points)).Headers);
        foreach (var source in new[] { nameof(Unnamed), nameof(Erased), nameof(Arrays) })
            Assert.Equal(["Column 1", "Column 2"], Read(source).Headers);
        var table = Read(nameof(Arrays), "N", "Text");
        Assert.Equal(["N", "Text"], table.Headers);
        Assert.Equal([true, false], table.Numeric);
        Assert.Equal(["2", "null"], table.Rows[0]);
        Assert.Equal(["1", "a"], table.Rows[1]);
    }

    private static int reads, iterations;
    private static IEnumerable<object> Lazy
    {
        get { reads++; return Rows(); }
    }

    private static IEnumerable<object> Rows()
    {
        iterations++;
        yield return new { A = "a|b\\c\r\nd", B = (int?)null };
    }

    [DocFile]
    [DocContent("Start")]
    [DocExample(typeof(Report), nameof(Report.Show))]
    [DocTable(typeof(DocTableTests), nameof(Lazy), "A|B", "C", NullValue = "—")]
    [DocLineChart(typeof(DocTableTests), nameof(Points), "Trend", "Time", "N")]
    private class Report
    {
        [CodeExample]
        [DocTable(typeof(DocTableTests), nameof(Points))]
        [DocBarChart(typeof(DocTableTests), nameof(Points), "Bars", "Time", "N")]
        public void Show() { }
    }

    [Fact]
    public void External_tables_render_once_in_fragment_order_and_escape_markdown()
    {
        reads = iterations = 0;
        var previous = TheScribe.GetArtery;
        var collector = Collect.ValuesOf<string>();
        try
        {
            TheScribe.GetArtery = _ => collector;
            Explain.OnlyThis<Report>("ignored.md");
        }
        finally { TheScribe.GetArtery = previous; }
        Assert.Equal(1, reads);
        Assert.Equal(1, iterations);
        var output = string.Join("\n", collector.Values);
        Assert.DoesNotContain("[DocTable", output);
        var start = 0;
        foreach (var part in new[] { "Start", "void Show", @"| A\|B | C |", @"| a\|b\\c<br>d | — |",
            "line [3, 1]", "| UTC | Below Zero |", "|---|---:|", "| a | 3 |", "| b | 1 |", "bar [3, 1]" })
        {
            var index = output.IndexOf(part, start, StringComparison.Ordinal);
            Assert.True(index >= 0, $"Expected {part} in {output}");
            start = index + part.Length;
        }
    }

    private static string Text => "abc";
    private static int[] Scalars => [1];
    private static object?[] NullRow => [null];
    private static object[] Mixed => [new { A = 1 }, new { B = 2 }];
    private static int[][] Ragged => [[1], [1, 2]];
    private static int[][] NoColumns => [[]];

    [Theory]
    [InlineData("Missing", "not found")]
    [InlineData(nameof(Text), "enumerable")]
    [InlineData(nameof(Scalars), "unsupported")]
    [InlineData(nameof(NullRow), "row 1 is null")]
    [InlineData(nameof(Mixed), "row 2 has inconsistent shape")]
    [InlineData(nameof(Ragged), "row 2 has 2 columns")]
    [InlineData(nameof(NoColumns), "unsupported")]
    [InlineData(nameof(Unknown), "explicit headers")]
    [InlineData(nameof(Points), "expected 2 headers, received 1", "Time")]
    [InlineData(nameof(Arrays), "unique", "A", "A")]
    [InlineData(nameof(Arrays), "non-empty", "", "B")]
    public void Diagnostics_identify_the_source_and_problem(string source, string reason, params string[] headers)
    {
        var error = Assert.Throws<InvalidOperationException>(() => Read(source, headers));
        Assert.Contains(source, error.Message);
        Assert.Contains(reason, error.Message);
    }
}
