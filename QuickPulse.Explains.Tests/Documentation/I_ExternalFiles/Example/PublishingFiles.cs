namespace QuickPulse.Explains.Tests.BookExamples.ExternalFiles;

using QuickPulse.Explains;

[DocFile]
public class PublishingFiles
{
    [DocHeader("Publishing commands")]
    [DocCodeFile("Inputs/publish.sh", "sh", skipLines: 2, numberOfLines: 2)]
    [DocRawFile("Inputs/notes.md")]
    public void PublishingCommands() { }
}
