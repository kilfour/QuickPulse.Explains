using QuickPulse.Explains.Tests.BookExamples.Handbook;

namespace QuickPulse.Explains.Tests.Documentation.D_Publishing;

[DocFile]
[DocFileHeader("Choose How to Publish")]
[DocContent("""
Use the same documentation classes to write a single page, a combined book, or a folder of linked pages. This example starts at `Handbook`. Its namespace contains the root page, and the child namespace `Topics` contains `Setup`.
""")]
[DocCodeFile("HandbookPages.cs", "csharp")]
[DocContent("In your documentation runner, import `QuickPulse.Explains` and the namespace that contains `Handbook`. These calls write all three versions under `outputDirectory`:")]
[DocExample(typeof(Publishing), nameof(Publish))]
[DocHeader("One page with OnlyThis")]
[DocContent("`OnlyThis<Handbook>` writes just the selected page and any sections it explicitly includes. This fixture has no includes, so `Handbook.md` contains only the handbook:")]
[DocCodeFile("Expected/Handbook.md", "markdown")]
[DocHeader("One book with This")]
[DocContent("`This<Handbook>` also discovers pages in the root namespace and its descendants. It writes one file, `Book.md`. The child namespace puts `Setup` one heading level below `Handbook`:")]
[DocCodeFile("Expected/Book.md", "markdown")]
[DocHeader("A folder of linked pages with These")]
[DocContent("`These<Handbook>` writes one file per page. The child namespace becomes a subfolder, and each page starts at heading level one. The contents file, `Site/ToC.md`, lists the pages in navigation order:")]
[DocCodeFile("Expected/Site/ToC.md", "markdown")]
[DocContent("On each page, ◀ goes to the previous page, △ goes to the contents, and ▶ goes to the next page. The first page, `Site/Handbook.md`, has no previous page:")]
[DocCodeFile("Expected/Site/Handbook.md", "markdown")]
[DocContent("The last page, `Site/Topics/Setup.md`, links back up one directory to the handbook and the contents. Its next arrow has no link:")]
[DocCodeFile("Expected/Site/Topics/Setup.md", "markdown")]
public class Publishing
{
    [Fact]
    public void Publishes_the_exact_files_shown_in_the_book()
    {
        var outputDirectory = Directory.CreateTempSubdirectory("explains-publishing-");
        try
        {
            Publish(outputDirectory.FullName);

            var expectedDirectory = Path.Combine(BookSourceDirectory(), "Expected");
            var paths = RelativeFiles(expectedDirectory);
            Assert.Equal(paths, RelativeFiles(outputDirectory.FullName));
            foreach (var path in paths)
            {
                var expected = File.ReadAllText(Path.Combine(expectedDirectory, path)).ReplaceLineEndings("\n");
                var actual = File.ReadAllText(Path.Combine(outputDirectory.FullName, path)).ReplaceLineEndings("\n");
                Assert.Equal(expected, actual);
            }
        }
        finally
        {
            outputDirectory.Delete(recursive: true);
        }
    }

    [CodeSnippet]
    private static void Publish(string outputDirectory)
    {
        Explain.OnlyThis<Handbook>(Path.Combine(outputDirectory, "Handbook.md"));
        Explain.This<Handbook>(Path.Combine(outputDirectory, "Book.md"));
        Explain.These<Handbook>(Path.Combine(outputDirectory, "Site"));
    }

    private static string[] RelativeFiles(string directory) =>
        Directory.GetFiles(directory, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(directory, path).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .ToArray();

    private static string BookSourceDirectory(
        [System.Runtime.CompilerServices.CallerFilePath] string sourceFile = "") =>
        Path.GetDirectoryName(sourceFile)!;
}
