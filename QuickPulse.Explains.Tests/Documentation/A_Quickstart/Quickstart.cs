using QuickPulse.Explains.Tests.BookExamples;

namespace QuickPulse.Explains.Tests.Documentation.A_Quickstart;

[DocFile]
[DocFileHeader("Quickstart")]
[DocContent("""
Generate your first Markdown page from a C# class. In your .NET project, install QuickPulse.Explains:

```sh
dotnet add package QuickPulse.Explains
```

Add a class marked with `DocFile`:
""")]
[DocCodeFile("ReleaseNotes.cs", "csharp", skipLines: 2)]
[DocContent("In your documentation runner, import `QuickPulse.Explains` and the namespace containing `ReleaseNotes`. Set `outputPath` to `ReleaseNotes.md` and call:")]
[DocExample(typeof(Quickstart), nameof(Publish))]
[DocContent("The generator turns the class name into a title. This is the entire file:")]
[DocCodeFile("ReleaseNotes.expected.md", "markdown")]
public class Quickstart
{
    [Fact]
    public void Publishes_the_page_shown_in_the_book() =>
        PublishedExample.AssertMarkdown(Publish, "ReleaseNotes.expected.md");

    [CodeSnippet]
    private static void Publish(string outputPath)
    {
        Explain.OnlyThis<ReleaseNotes>(outputPath);
    }
}
