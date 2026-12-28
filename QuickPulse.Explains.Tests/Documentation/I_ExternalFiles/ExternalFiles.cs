using System.Runtime.CompilerServices;
using QuickPulse.Explains.Exceptions;
using QuickPulse.Explains.Tests.BookExamples.ExternalFiles;

namespace QuickPulse.Explains.Tests.Documentation.I_ExternalFiles;

[DocFile]
[DocFileHeader("External Files Reference")]
[DocContent("""
`DocCodeFile` displays an external file in a fenced block. `DocRawFile` inserts external Markdown into the page. Both can appear on a class or a method, and you can apply each more than once.

The attributes below appear in `Example/PublishingFiles.cs`. Explains resolves `Inputs/publish.sh` and `Inputs/notes.md` under `Example/`, the directory containing that C# file. The Markdown can be written to a different directory. Keep the input files at their caller-relative paths when publishing.
""")]
[DocCodeFile("Example/PublishingFiles.cs", "csharp", skipLines: 2)]
[DocHeader("Select a line range")]
[DocContent("Here is the complete `Example/Inputs/publish.sh` input:")]
[DocCodeFile("Example/Inputs/publish.sh", "sh")]
[DocContent("""
`skipLines: 2` skips the shebang and `set -eu`. `numberOfLines: 2` takes the next two lines and leaves the final `echo` out of the page. If you omit the count, Explains takes all remaining lines. The language argument sets the fence label and defaults to an unlabeled fence.
""")]
[DocHeader("Insert Markdown directly")]
[DocContent("Here is the `Example/Inputs/notes.md` input. Its heading and list become part of the output page:")]
[DocCodeFile("Example/Inputs/notes.md", "markdown")]
[DocContent("Publishing `PublishingFiles` with `Explain.OnlyThis` produces:")]
[DocCodeFile("PublishingFiles.expected.md", "markdown")]
[DocHeader("Missing files")]
[DocContent("These two pages point to inputs that are absent:")]
[DocCodeFile("Example/MissingFiles.cs", "csharp", skipLines: 2)]
[DocContent("""
`Explain.OnlyThis<MissingCodeFile>` throws `DocCodeFileNotFoundException`, and `Explain.OnlyThis<MissingRawFile>` throws `DocRawFileNotFoundException`. Each message includes the path resolved from the declaring C# file. Use that path to check the input's filename and location.
""")]
public class ExternalFiles
{
    [Fact]
    public void Publishes_the_selected_lines_and_raw_markdown_shown_in_the_book() =>
        PublishedExample.AssertMarkdown(Explain.OnlyThis<PublishingFiles>, "PublishingFiles.expected.md");

    [Fact]
    public void Missing_code_file_reports_the_resolved_caller_relative_path()
    {
        var exception = Assert.Throws<DocCodeFileNotFoundException>(
            () => PublishedExample.ReadMarkdown(Explain.OnlyThis<MissingCodeFile>));
        Assert.Contains($"DocCodeFile not found at '{InputPath("Inputs/missing.sh")}'.", exception.Message);
    }

    [Fact]
    public void Missing_raw_file_reports_the_resolved_caller_relative_path()
    {
        var exception = Assert.Throws<DocRawFileNotFoundException>(
            () => PublishedExample.ReadMarkdown(Explain.OnlyThis<MissingRawFile>));
        Assert.Contains($"DocRawFile not found at '{InputPath("Inputs/missing.md")}'.", exception.Message);
    }

    private static string InputPath(string relativePath, [CallerFilePath] string chapterFile = "") =>
        Path.Combine(Path.GetDirectoryName(chapterFile)!, "Example", relativePath);
}
