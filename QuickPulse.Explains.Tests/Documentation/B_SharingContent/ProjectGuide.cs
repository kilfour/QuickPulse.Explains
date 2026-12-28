namespace QuickPulse.Explains.Tests.BookExamples;

using QuickPulse.Explains;

[DocFile]
public class ProjectGuide
{
    [DocHeader("Before you publish")]
    [DocInclude(typeof(ReleaseChecklist))]
    public void BeforePublishing() { }
}

public class ReleaseChecklist
{
    [DocHeader("Run the tests")]
    public void RunTheTests() { }
}
