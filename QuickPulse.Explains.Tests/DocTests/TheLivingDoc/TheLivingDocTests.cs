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
    [DocHeader("Line and bar charts")]
    [DocContent(@"Use `DocLineChart` to show a trend or `DocBarChart` to compare values.
Both read numeric (x, y) pairs from a static field or property. Mermaid displays the x labels in the order supplied.
Omit the last two arguments to scale the vertical axis automatically.

Include this example with `[DocInclude(typeof(ResponseTimes), noHeader: true)]`.
")]
    [DocCodeFile("ResponseTimes.cs", "csharp", skipLines: 2)]
    [DocInclude(typeof(ResponseTimes), noHeader: true)]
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
    }
}
