using QuickPulse.Explains.Exceptions;
using QuickPulse.Explains.Tests.BookExamples.Failures;
using QuickPulse.Explains.Tests.BookExamples.Failures.Reserved;

namespace QuickPulse.Explains.Tests.Documentation.M_Troubleshooting;

[DocFile]
[DocFileHeader("Troubleshoot Publishing")]
[DocContent("Start with the type, member, or path named in the error. The compiled examples below trigger four publishing failures through the public API:")]
[DocCodeFile("PublishingFailures.cs", "csharp")]
[DocHeader("The example exists, but Explains cannot find it")]
[DocContent("`Explain.OnlyThis<UnmarkedExample>` throws `CodeExampleNotFoundException`:")]
[DocCodeFile("UnmarkedExample.expected.txt", "text")]
[DocContent("Here, `Delay` is a real method. Add `CodeExample` to publish its declaration or `CodeSnippet` to publish its body. If the member is already marked, check the source type and the member name in `DocExample`.")]
[DocHeader("A replacement search string is empty")]
[DocContent("`Explain.OnlyThis<EmptyReplacement>` throws `EmptyStringUsedInCodeReplaceAttributeException`:")]
[DocCodeFile("EmptyReplacement.expected.txt", "text")]
[DocContent("Supply the literal text to search for as the first argument. An empty second argument removes a match, and `CodeRemove` expresses that directly.")]
[DocHeader("Two sections include each other")]
[DocContent("`Explain.OnlyThis<CyclicPage>` throws `InvalidOperationException` and lists the cycle:")]
[DocCodeFile("IncludeCycle.expected.txt", "text")]
[DocContent("Break the cycle by removing one of the includes or by moving the shared text into a separate type that both pages can include.")]
[DocHeader("A page conflicts with ToC.md")]
[DocContent("`Explain.These<ToC>` throws `InvalidOperationException` before writing any pages:")]
[DocCodeFile("ReservedContents.expected.txt", "text")]
[DocContent("Rename the root-level page class to give it a unique output filename. `DocFileHeader` changes the visible heading while the class name supplies the filename.")]
public class Troubleshooting
{
    [Fact]
    public void Missing_example_reports_the_member_shown_in_the_book()
    {
        var exception = Assert.Throws<CodeExampleNotFoundException>(
            () => PublishedExample.ReadMarkdown(Explain.OnlyThis<UnmarkedExample>));
        PublishedExample.AssertMarkdownText(Diagnostic(exception), "UnmarkedExample.expected.txt");
    }

    [Fact]
    public void Empty_replacement_reports_the_member_shown_in_the_book()
    {
        var exception = Assert.Throws<EmptyStringUsedInCodeReplaceAttributeException>(
            () => PublishedExample.ReadMarkdown(Explain.OnlyThis<EmptyReplacement>));
        PublishedExample.AssertMarkdownText(Diagnostic(exception), "EmptyReplacement.expected.txt");
    }

    [Fact]
    public void Include_cycle_reports_the_chain_shown_in_the_book()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => PublishedExample.ReadMarkdown(Explain.OnlyThis<CyclicPage>));
        PublishedExample.AssertMarkdownText(Diagnostic(exception), "IncludeCycle.expected.txt");
    }

    [Fact]
    public void Reserved_contents_path_reports_the_conflict_before_writing_pages()
    {
        var outputDirectory = Directory.CreateTempSubdirectory("explains-contents-");
        try
        {
            var exception = Assert.Throws<InvalidOperationException>(() => Explain.These<ToC>(outputDirectory.FullName));
            PublishedExample.AssertMarkdownText(Diagnostic(exception), "ReservedContents.expected.txt");
            Assert.Empty(outputDirectory.EnumerateFileSystemInfos());
        }
        finally
        {
            outputDirectory.Delete(recursive: true);
        }
    }

    private static string Diagnostic(Exception exception) => exception.Message.Trim('\r', '\n') + "\n";
}
