using QuickPulse.Explains.Tests.BookExamples.TabularData;

namespace QuickPulse.Explains.Tests.Documentation.J_Tables;

[DocFile]
[DocFileHeader("Tables Reference")]
[DocContent("""
Chapter E used `DocTable` to build a linked index and to display measured response times. This reference focuses on data tables. Put `DocTable` on a class or method and name a static field or readable static property that returns an enumerable of rows. Use the overload with a source type when the member lives elsewhere, as the named tuple example does with Chapter E's tested `ResponseTimes.Samples`.
""")]
[DocCodeFile("TableExamples.cs", "csharp", skipLines: 2)]
[DocHeader("Row shapes and headings")]
[DocContent("""
- Records, anonymous objects, and other objects with public readable instance properties use those properties as columns. Explains splits names such as `ElapsedMilliseconds` into words.
- Named value tuples use the names declared on the data member. Unnamed tuples and one-dimensional arrays use `Column 1`, `Column 2`, and so on.
- Explicit headers replace the inferred names in column order. Supply one non-empty, unique header per column. Numeric columns are right-aligned.
""")]
[DocHeader("Null cells and empty sequences")]
[DocContent("""
A null cell displays `null` by default. Set `NullValue` to override it, as the array example does with an em dash. A null row is invalid.

An empty sequence can still produce headers when its declared element type supplies the schema, as an empty record sequence does. For empty array rows or an untyped sequence, supply explicit headers so Explains knows the table width.

Publishing `TableExamples` with `Explain.OnlyThis` produces:
""")]
[DocCodeFile("TableExamples.expected.md", "markdown")]
[DocHeader("Invalid rows and headers")]
[DocContent("""
Rows must have the same runtime type and column count. Use a supported row shape for each item. For example, an `int[]` can be a row inside an enumerable, while an enumerable of individual integers supplies scalar rows and fails.

The following compiled fixtures fail when published. `InvalidOperationException` names the source member and, for invalid rows, gives the one-based row number. Header errors identify the missing schema or the expected column count.
""")]
[DocCodeFile("InvalidTables.cs", "csharp", skipLines: 2)]
public class Tables
{
    [Fact]
    public void Publishes_the_tables_shown_in_the_book() =>
        PublishedExample.AssertMarkdown(Explain.OnlyThis<TableExamples>, "TableExamples.expected.md");

    [Fact]
    public void Invalid_rows_report_the_source_and_row_number()
    {
        AssertTableError<NullRowTable>(nameof(NullRowTable.Rows), "row 2 is null");
        AssertTableError<MixedRowTable>(nameof(MixedRowTable.Rows), "row 2 has inconsistent shape");
        AssertTableError<RaggedRowTable>(nameof(RaggedRowTable.Rows), "row 2 has 1 columns, expected 2");
        AssertTableError<ScalarRowTable>(nameof(ScalarRowTable.Rows), "row 1 has unsupported row type");
    }

    [Fact]
    public void Invalid_headers_report_the_source_and_schema_problem()
    {
        AssertTableError<EmptyArrayTable>(nameof(EmptyArrayTable.Rows), "is empty. Supply explicit headers");
        AssertTableError<WrongHeaderCountTable>(nameof(WrongHeaderCountTable.Rows), "expected 2 headers, received 1");
    }

    private static void AssertTableError<T>(string member, string problem)
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => PublishedExample.ReadMarkdown(Explain.OnlyThis<T>));
        Assert.Contains($"Table data member '{typeof(T).FullName}.{member}'", exception.Message);
        Assert.Contains(problem, exception.Message);
    }
}
