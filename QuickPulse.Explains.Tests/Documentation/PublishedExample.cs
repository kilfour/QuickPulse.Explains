using System.Runtime.CompilerServices;

namespace QuickPulse.Explains.Tests.Documentation;

internal static class PublishedExample
{
    internal static void AssertMarkdown(
        Action<string> publish,
        string expectedFile,
        [CallerFilePath] string chapterFile = "")
        => AssertMarkdownText(ReadMarkdown(publish), expectedFile, chapterFile);

    internal static void AssertMarkdownText(
        string actual,
        string expectedFile,
        [CallerFilePath] string chapterFile = "")
    {
        var expectedPath = Path.Combine(Path.GetDirectoryName(chapterFile)!, expectedFile);
        Assert.Equal(File.ReadAllText(expectedPath).ReplaceLineEndings("\n"), actual.ReplaceLineEndings("\n"));
    }

    internal static string ReadMarkdown(Action<string> publish)
    {
        var outputDirectory = Directory.CreateTempSubdirectory("explains-book-");
        var outputPath = Path.Combine(outputDirectory.FullName, "page.md");
        try
        {
            publish(outputPath);
            return File.ReadAllText(outputPath).ReplaceLineEndings("\n");
        }
        finally
        {
            File.Delete(outputPath);
            outputDirectory.Delete();
        }
    }
}
