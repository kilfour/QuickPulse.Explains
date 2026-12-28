namespace QuickPulse.Explains.Tests.BookExamples;

using QuickPulse.Explains;

[DocFile]
public class PublishOutputTests;

[DocFile]
[DocFileHeader("Choose an output path")]
[DocContent("Keep generated Markdown in the **docs** folder.")]
[DocHeader("Prepare the folder")]
[DocCode("mkdir -p docs", "sh")]
public class BookOutput
{
    [DocHeader("Set the filename")]
    [DocContent("Pass this path to your publishing call.")]
    [DocHeader("C# example", level: 1)]
    [DocCode("var outputPath = \"docs/book.md\";")]
    public void SetFilename() { }
}
