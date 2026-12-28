# Includes and Links Reference

|[◀](../F_PageStructure/PageStructure.md "Page Structure Reference")|[△](../ToC.md "Contents")|[▶](../H_SourceTransformations/RetryExamples.md "Retry Examples")|
|---|---|---|

Two deployment guides reuse the same retry checklist. The checklist includes links to a third page, so each guide needs link definitions relative to its own location.  
```csharp
using QuickPulse.Explains;

namespace QuickPulse.Explains.Tests.BookExamples.Deployment
{
    [DocFile]
    [DocInclude(typeof(DeploymentNotes))]
    public class DeploymentGuide;

    [DocInclude(typeof(RetryNotes), noHeader: true)]
    public class DeploymentNotes;

    [DocHeader("Retry checklist")]
    [DocContent("Review the [retry settings][Retries] or open the [settings page][DeploymentSettings].")]
    [DocLink(typeof(Reference.DeploymentSettings), "Retries", section: "Retry settings")]
    [DocLink(typeof(Reference.DeploymentSettings))]
    public class RetryNotes;
}

namespace QuickPulse.Explains.Tests.BookExamples.Deployment.Operations
{
    [DocFile]
    public class OnCallGuide
    {
        [DocHeader("During an incident")]
        [DocInclude(typeof(DeploymentNotes), noHeader: true)]
        public void DuringAnIncident() { }
    }
}

namespace QuickPulse.Explains.Tests.BookExamples.Deployment.Reference
{
    [DocFile]
    [DocHeader("Retry settings")]
    [DocContent("Set the maximum number of retry attempts.")]
    public class DeploymentSettings;
}
```
Publish both guides and the settings page together. This example turns off page navigation so the output shows the links contributed by the shared content:  
```csharp
Explain.These<DeploymentGuide>(outputDirectory, navigation: false);
```
## Include shared content
`DocInclude(typeof(DeploymentNotes))` inserts the type's documentation and its title. The included type can omit `DocFile` when it serves only as shared content. Apply `DocInclude` to a class or a method, and repeat it to insert multiple sections.

Here, `DeploymentNotes` includes `RetryNotes`, which makes this a nested include. `noHeader: true` suppresses the title of that included type while keeping its body, including any explicit headings. Heading depth still reflects the include context. An include cycle fails during composition.

The root `DeploymentGuide.md` keeps the **Deployment Notes** title and the explicit **Retry checklist** heading:  
```markdown
# Deployment Guide
## Deployment Notes
#### Retry checklist
Review the [retry settings][Retries] or open the [settings page][DeploymentSettings].  

[Retries]: Reference/DeploymentSettings.md#retry-settings

[DeploymentSettings]: Reference/DeploymentSettings.md
```
## Link to a page or section
Put `DocLink` on a class and refer to its label with Markdown such as `[retry settings][Retries]`. When you omit the label, it defaults to the target type's name. Omit `section` to link to the page, or supply the heading text to link to a section. In this example, `Retry settings` becomes `#retry-settings`.

The shared link definitions resolve from each published page. In `Operations/OnCallGuide.md`, the links start with `../Reference/` because the guide is one directory deeper. This guide also uses `noHeader: true` on the outer include, so **Deployment Notes** is omitted here:  
```markdown
# On Call Guide
## During an incident
#### Retry checklist
Review the [retry settings][Retries] or open the [settings page][DeploymentSettings].  

[Retries]: ../Reference/DeploymentSettings.md#retry-settings

[DeploymentSettings]: ../Reference/DeploymentSettings.md
```
Both guides link to `Reference/DeploymentSettings.md`. Its heading supplies the section named by the link:  
```markdown
# Deployment Settings
## Retry settings
Set the maximum number of retry attempts.
```

|[◀](../F_PageStructure/PageStructure.md "Page Structure Reference")|[△](../ToC.md "Contents")|[▶](../H_SourceTransformations/RetryExamples.md "Retry Examples")|
|---|---|---|

