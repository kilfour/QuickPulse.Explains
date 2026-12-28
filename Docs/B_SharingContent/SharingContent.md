# Sharing Content

|[◀](../A_Quickstart/Quickstart.md "Quickstart")|[△](../ToC.md "Contents")|[▶](../C_DocumentingATest/DocumentingATest.md "Turn a Test into a Documented Example")|
|---|---|---|

Use `DocInclude` to reuse a section across pages. Here, `ProjectGuide` pulls in
`ReleaseChecklist` beneath its own heading. The checklist can be shared without
marking it as a standalone page.  
```csharp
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
```
Publish the guide with the same API as in the quickstart:  
```csharp
Explain.OnlyThis<ProjectGuide>(outputPath);
```
The generated page contains the host heading, the included title, and the checklist heading:  
```markdown
# Project Guide
## Before you publish
## Release Checklist
### Run the tests
```

|[◀](../A_Quickstart/Quickstart.md "Quickstart")|[△](../ToC.md "Contents")|[▶](../C_DocumentingATest/DocumentingATest.md "Turn a Test into a Documented Example")|
|---|---|---|

