using QuickPulse.Explains.Tests.BookExamples;

namespace QuickPulse.Explains.Tests.Documentation.F_PageStructure;

[DocFile]
[DocFileHeader("Page Structure Reference")]
[DocContent("A page has a class-level title and an ordered body of headings, prose, and code. These two classes show the default title and a page with an explicit title and body:")]
[DocCodeFile("PageExamples.cs", "csharp", skipLines: 2)]
[DocHeader("Page markers and titles")]
[DocContent("""
`[DocFile]` marks a class for publishing. Put it once on the class.

`[DocFileHeader("Choose an output path")]` sets the page title. It also goes once on the class. Supply the title text and the renderer adds the heading markers. With no override, Explains derives the title from the class name and removes a trailing `Test` or `Tests`.

Publishing `PublishOutputTests` with `Explain.OnlyThis` produces:
""")]
[DocCodeFile("PublishOutputTests.expected.md", "markdown")]
[DocHeader("Headings, prose, and code")]
[DocContent("""
Use these attributes on the class or its methods. You can apply each more than once.

- `DocHeader(text, level: 0)` adds a heading at the current body level. In a standalone page, the body starts at `##`. The offset is relative to that level, so `level: 1` yields `###`.
- `DocContent(text)` writes plain text or Markdown and adds a Markdown line break. The bold text in this example comes directly from the attribute.
- `DocCode(content, language: "csharp")` fences literal code. Set `language` for another language, as the shell example does. The renderer trims whitespace around the block.

Publishing `BookOutput` with `Explain.OnlyThis` produces the class-level fragments followed by the method-level fragments:
""")]
[DocCodeFile("BookOutput.expected.md", "markdown")]
public class PageStructure
{
    [Fact]
    public void Publishes_the_default_title_shown_in_the_book() =>
        PublishedExample.AssertMarkdown(Explain.OnlyThis<PublishOutputTests>, "PublishOutputTests.expected.md");

    [Fact]
    public void Publishes_the_title_and_ordered_fragments_shown_in_the_book() =>
        PublishedExample.AssertMarkdown(Explain.OnlyThis<BookOutput>, "BookOutput.expected.md");
}
