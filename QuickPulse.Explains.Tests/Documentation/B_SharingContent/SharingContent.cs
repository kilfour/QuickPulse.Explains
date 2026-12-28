using QuickPulse.Explains.Tests.BookExamples;

namespace QuickPulse.Explains.Tests.Documentation.B_SharingContent;

[DocFile]
[DocFileHeader("Sharing Content")]
[DocContent("""
Use `DocInclude` to reuse a section across pages. Here, `ProjectGuide` pulls in
`ReleaseChecklist` beneath its own heading. The checklist can be shared without
marking it as a standalone page.
""")]
[DocCodeFile("ProjectGuide.cs", "csharp", skipLines: 2)]
[DocContent("Publish the guide with the same API as in the quickstart:")]
[DocExample(typeof(SharingContent), nameof(Publish))]
[DocContent("The generated page contains the host heading, the included title, and the checklist heading:")]
[DocCodeFile("ProjectGuide.expected.md", "markdown")]
public class SharingContent
{
    [Fact]
    public void Publishes_the_complete_heading_sequence_shown_in_the_book() =>
        PublishedExample.AssertMarkdown(Publish, "ProjectGuide.expected.md");

    [CodeSnippet]
    private static void Publish(string outputPath)
    {
        Explain.OnlyThis<ProjectGuide>(outputPath);
    }
}
