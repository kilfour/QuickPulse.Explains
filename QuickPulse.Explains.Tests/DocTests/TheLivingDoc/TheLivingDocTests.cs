using QuickPulse.Arteries;
using QuickPulse.Explains.Monastery;
using QuickPulse.Explains.Tests._Tools;
using QuickPulse.Explains.Text;

namespace QuickPulse.Explains.Tests.DocTests.TheLivingDoc;

[DocFile]
[DocContent(
@"Mark the source with `CodeExample` or `CodeSnippet`, then use `DocExample` where the code should appear.
Keep the original C# files available when generating documentation. The generator reads them using the file path and line recorded at compile time.

```csharp
[DocFile]
[DocExample(typeof(Settings), nameof(Settings.RetryLimit))]
public class Guide { }
```
")]
[DocCodeFile("Settings.cs", "csharp", skipLines: 2)]
[DocContent("The generated example shows the replacement. The value in the running program stays the same.")]
[DocExample(typeof(Settings), nameof(Settings.RetryLimit))]
public class TheLivingDocTests
{
    [Fact]
    public void CodeFile_includes_the_original_declaration_without_the_namespace()
    {
        var collector = Collect.ValuesOf<string>();
        TheScribe.GetArtery = _ => collector;
        Explain.OnlyThis<TheLivingDocTests>("ignored.md");
        var source = Assert.Single(collector.Values, line => line.StartsWith("public class Settings"));
        Assert.Contains("public int RetryLimit => 3;", source);
    }

    [Fact]
    [DocHeader("Choosing what to extract")]
    [DocContent("`CodeExample` includes the full declaration of a class, struct, method, constructor, property or field.")]
    public void CodeExample()
    {
        using var module = DynamicModuleBuilder.Create();
        var includedType = DynamicTypeBuilder.Create("SomeOtherClass", module)
            .WithVoidMethod<CodeExampleAttribute>("MyMethod", "code.cs", 1)
            .Build();
        var type = DynamicTypeBuilder.Create("TheLivingDoc", module)
           .WithClassAttribute<DocFileAttribute>()
           .WithClassAttribute<DocExampleAttribute>(includedType, "MyMethod", "csharp")
           .Build();
        var collector = Collect.ValuesOf<string>();
        var previousArtery = TheScribe.GetArtery;
        var codeLocator = new CodeLocatorMock()
            .Add("code.cs", 0,
                "[CodeExample]",
                "public static class Demo {",
                "    public static void Run() {",
                "        Console.WriteLine(\"Hi\");",
                "    }",
                "}",
                "not interested");
        var previousCodeLocator = TheArchivist.GetCodeLocator;
        try
        {
            TheScribe.GetArtery = _ => collector;
            TheArchivist.GetCodeLocator = () => codeLocator;
            ExplainThis.Invoke(type, "whatever");
        }
        finally
        {
            TheScribe.GetArtery = previousArtery;
            TheArchivist.GetCodeLocator = previousCodeLocator;
        }

        var reader = LinesReader.FromStringList([.. collector.Values.SelectMany(a => a.Split(Environment.NewLine))]);
        Assert.Equal(
            [
                "# The Living Doc",
                "```csharp",
                "public static class Demo {",
                "    public static void Run() {",
                "        Console.WriteLine(\"Hi\");",
                "    }",
                "}",
                "```",
            ], reader.NextLines(8));
        Assert.True(reader.EndOfContent());
    }

    [Fact]
    [DocContent(
@"`CodeSnippet` extracts a method or constructor body, a property expression, initializer or getter body, or a field initializer.

Use `[DocExample(typeof(Settings))]` for a marked type. For a member, supply its name as the second argument.
Use `"".ctor""` for an instance constructor and `"".cctor""` for a static constructor. Mark only one overload per name.

### Transforming extracted code

The generator removes documentation attributes, then applies `CodeReplace` and `CodeRemove` in order.
Both match literal text within each line. For custom formatting, implement `ICodeFormatter` from
`QuickPulse.Explains.Formatters` and apply `[CodeFormat(typeof(MyFormatter))]`.
The formatter needs a public parameterless constructor. Formatters run before the generator removes common indentation.

### Including external files

`[DocCodeFile(""Example.cs"", ""csharp"", skipLines: 2, numberOfLines: 5)]` skips two lines and displays the next five in a code block.
Omit `numberOfLines` to include all remaining lines. Use `[DocRawFile(""notes.md"")]` to insert Markdown directly.
Relative paths start in the directory containing the source file where you applied the attribute.
")]
    public void Replacement_changes_only_the_documented_value()
    {
        var collector = Collect.ValuesOf<string>();
        TheScribe.GetArtery = _ => collector;
        Explain.OnlyThis<TheLivingDocTests>("ignored.md");
        Assert.Contains("public int RetryLimit => 5;", collector.Values);
        Assert.Equal(3, new Settings().RetryLimit);
    }

    [Fact]
    [DocHeader("Tables from executable data")]
    [DocContent(@"Use `[DocTable(nameof(Results))]` on a class or method to display rows from a static field or property.
The first table calculates Fahrenheit and the freezing flag for each available reading. The second keeps the missing reading, labels the units and displays a dash for null.
")]
    [DocCodeFile("Temperatures.cs", "csharp", skipLines: 2)]
    [DocInclude(typeof(Temperatures), noHeader: true)]
    [DocContent(@"Public readable properties supply the columns of anonymous objects, records and classes. Named tuples keep their names when the field or property declares them. Unnamed tuples and arrays use `Column 1`, `Column 2` and so on.
Pass one heading per column to override the defaults. For another type, use `[DocTable(typeof(Temperatures), nameof(Temperatures.Readings))]`.
Rows must have the same type and width. For an empty sequence of arrays or objects without a declared schema, supply headings.")]
    public void Tables_show_calculated_and_missing_readings()
    {
        var collector = Collect.ValuesOf<string>();
        TheScribe.GetArtery = _ => collector;
        Explain.OnlyThis<TheLivingDocTests>("ignored.md");
        Assert.Contains("| 0 | 10:00 | -5 | 23 | true |", collector.Values);
        Assert.Contains("| 10:45 | — |", collector.Values);
    }

    [Fact]
    [DocHeader("Line and bar charts")]
    [DocContent(@"Use `DocLineChart` to show a trend or `DocBarChart` to compare values.
Both read (x, y) pairs with numeric or string X labels from a static field or property. Mermaid displays the labels in the order supplied.
Omit the last two arguments to scale the vertical axis automatically.

The table and line chart below both read the same response time samples. Include this example with `[DocInclude(typeof(ResponseTimes), noHeader: true)]`.
")]
    [DocCodeFile("ResponseTimes.cs", "csharp", skipLines: 2)]
    [DocInclude(typeof(ResponseTimes), noHeader: true)]
    [DocContent(@"To compare lines or bars, return a sequence of `ChartSeries` with distinct names.
Each series takes `(string, double)` or `(double, double)` points with the same X values in the same order.
Mermaid spaces labels equally, even for irregular times. All series share one Y scale.
Use `typeof(Source)` before the member name to read from another type.

Named lines use the native legend in Mermaid 11.17.0 or later. Older viewers may omit the legend.
Where values coincide, the last line drawn covers earlier lines.
")]
    [DocCodeFile("EnergyProfiles.cs", "csharp", skipLines: 2)]
    [DocInclude(typeof(EnergyProfiles), noHeader: true)]
    [DocContent(@"
The first bar chart shows which meter readings are available. The second compares three ways to calculate energy for each 15-minute interval. LeftHours needs the starting reading, RightHours needs the ending reading, and TrapezoidalHours needs both. Only the interval starting at 10:30 has both readings.

Mermaid overlays separate bar plots. To keep equal values visible, `DocBarChart` puts multiple series side by side in one colour. Each label ends with the series number from the legend below the chart. For example, `10:30/2` means RightHours at 10:30. Keep labels short because each series needs its own slot.
")]
    [DocCodeFile("Availability.cs", "csharp", skipLines: 2)]
    [DocInclude(typeof(Availability), noHeader: true)]
    public void Included_chart_reads_a_static_property_and_respects_axis_bounds()
    {
        var collector = Collect.ValuesOf<string>();
        TheScribe.GetArtery = _ => collector;
        Explain.OnlyThis<TheLivingDocTests>("ignored.md");
        var reader = LinesReader.FromStringList([.. collector.Values]);
        Assert.Equal("```mermaid", reader.SkipToLineContaining("```mermaid"));
        Assert.Equal("xychart-beta", reader.NextLine());
        Assert.Equal("    title \"Response time\"", reader.NextLine());
        Assert.Equal("    x-axis \"Minute\" [1, 2, 3, 4, 5]", reader.NextLine());
        Assert.Equal("    y-axis \"Milliseconds\" 0 --> 100", reader.NextLine());
        Assert.Equal("    line [80, 52, 64, 38, 25]", reader.NextLine());
        Assert.Equal("```", reader.NextLine());
        Assert.Equal("    line [300, 600, 450]", reader.SkipToLineContaining("line [300"));
        reader.SkipToLineContaining("Actual injection limit");
        Assert.Equal("    x-axis \"UTC\" [\"10:00\", \"10:15\", \"10:30\"]", reader.NextLine());
        Assert.Equal("    y-axis \"Flow (g/s)\"", reader.NextLine());
        Assert.Equal("    line \"Flow limit\" [100, 110, 120]", reader.NextLine());
        Assert.Equal("    line \"Gateway\" [100, 110, 0]", reader.NextLine());
        Assert.Equal("    line \"Direct sampling\" [100, 0, 0]", reader.NextLine());
        reader.SkipToLineContaining("title \"Reading availability\"");
        Assert.Equal("    x-axis \"UTC\" [\"10:00\", \"10:15\", \"10:30\", \"10:45\"]", reader.NextLine());
        Assert.Equal("    y-axis \"Available\" 0 --> 1", reader.NextLine());
        Assert.Equal("    bar [1, 0, 1, 1]", reader.NextLine());
        reader.SkipToLineContaining("title \"Interval availability\"");
        Assert.Equal("    x-axis \"UTC\" [\"10:00/1\", \"10:00/2\", \"10:00/3\", \"10:15/1\", \"10:15/2\", \"10:15/3\", \"10:30/1\", \"10:30/2\", \"10:30/3\"]", reader.NextLine());
        Assert.Equal("    y-axis \"Available\" 0 --> 1", reader.NextLine());
        Assert.Equal("    bar [1, 0, 0, 0, 1, 0, 1, 1, 1]", reader.NextLine());
        Assert.Equal("```", reader.NextLine());
        Assert.Contains("**/1** LeftHours · **/2** RightHours · **/3** TrapezoidalHours", reader.SkipToLineContaining("**/1**"));
    }

    [DocHeader("Collapsible sections")]
    [DocContent(@"Put `[DocDetails(""Validation"")]` before the first example. The section continues across methods until another `DocDetails`, a heading at the same or higher level, or the end of the chapter. Included types close their own sections.
Use the same level offset as `DocHeader`. For example, `[DocDetails(""Validation"", level: 1)]` keeps headings at level 2 inside. A new details section always replaces the previous one.

The next two tests share one summary. Expand it to see both checks.")]
    [Fact]
    [DocDetails("Validation")]
    [DocContent("A negative retry count is invalid.")]
    [DocExample(typeof(TheLivingDocTests), nameof(NegativeRetries))]
    [CodeExample]
    public void NegativeRetries()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Delay(-1));
    }

    [Fact]
    [DocContent("Zero retries require no delay.")]
    [DocExample(typeof(TheLivingDocTests), nameof(NoRetries))]
    [CodeExample]
    public void NoRetries()
    {
        Assert.Equal(TimeSpan.Zero, Delay(0));
    }

    [CodeExample]
    private static TimeSpan Delay(int retries)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(retries);
        return TimeSpan.FromSeconds(retries * 2);
    }

    [Fact]
    [DocDetails("Implementation details", Open = true)]
    [DocExample(typeof(TheLivingDocTests), nameof(Delay))]
    [DocEndDetails]
    [DocContent(@"The implementation starts expanded with `[DocDetails(""Implementation details"", Open = true)]`. An explicit `[DocEndDetails]` puts this paragraph outside it without a new heading.

The next section includes a table and a Mermaid chart. Use a Markdown viewer that supports HTML details and pipe tables. Viewers without Mermaid support show the chart source. Some viewers may have trouble sizing diagrams while hidden.")]
    [DocDetails("Response time samples and chart")]
    [DocInclude(typeof(ResponseTimes), noHeader: true)]
    public void RetryDelay()
    {
        Assert.Equal(TimeSpan.FromSeconds(4), Delay(2));
    }
}
