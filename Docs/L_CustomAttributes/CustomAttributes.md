# Custom Attributes Reference

|[◀](../K_Charts/Charts.md "Charts Reference")|[△](../ToC.md "Contents")|[▶](../M_Troubleshooting/Troubleshooting.md "Troubleshoot Publishing")|
|---|---|---|

Implement `IExplainsAttribute` to reuse a group of documentation fragments, code attributes, or both. `Expand()` returns the attributes to apply. These three bundles share the same interface:  
```csharp
using System.Runtime.CompilerServices;
using QuickPulse.Explains;

[AttributeUsage(AttributeTargets.Method)]
public sealed class UsageAttribute(string text) : Attribute, IExplainsAttribute
{
    public IEnumerable<Attribute> Expand() =>
    [
        new DocHeaderAttribute("Usage"),
        new DocContentAttribute(text)
    ];
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class RetrySnippetAttribute(
    [CallerFilePath] string file = "",
    [CallerLineNumber] int line = 0) : Attribute, IExplainsAttribute
{
    public IEnumerable<Attribute> Expand() =>
    [
        new CodeSnippetAttribute(file, line),
        new CodeReplaceAttribute("ForAttempt(3)", "ForAttempt(2)"),
        new CodeRemoveAttribute(" // Third retry test case")
    ];
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class DocumentedExampleAttribute(
    Type source,
    string member,
    [CallerFilePath] string file = "",
    [CallerLineNumber] int line = 0) : Attribute, IExplainsAttribute
{
    public IEnumerable<Attribute> Expand() =>
    [
        new DocHeaderAttribute("Combined bundle"),
        new DocExampleAttribute(source, member),
        new CodeExampleAttribute(file, line),
        new CodeRemoveAttribute(" // Test marker")
    ];
}
```
## Forward the file and line for extraction
When a bundle returns `CodeSnippetAttribute` or `CodeExampleAttribute`, capture **both** `CallerFilePath` and `CallerLineNumber` in the bundle constructor and pass both to the extraction marker, as `RetrySnippet` and `DocumentedExample` do above. They identify where the custom attribute was applied. If you leave them out when constructing the marker inside `Expand()`, its caller defaults point to the construction inside `Expand()`, in this case in `BundleAttributes.cs`, instead of the annotated source in `BundleExamples.cs`.  
## Apply the bundles and see the expansion order
```csharp
using QuickPulse.Explains;
using QuickPulse.Explains.Tests.Documentation.C_DocumentingATest;

[DocFile]
public class BundleExamples
{
    [DocContent("The retry policy takes a one-based attempt number.")]
    [Usage("Use the retry policy to calculate a delay.")]
    [DocContent("The next example shows the call.")]
    public void ShowUsage() { }

    [DocHeader("Code-only bundle")]
    [DocExample(typeof(RetrySamples), nameof(RetrySamples.Delay))]
    public void ShowDelay() { }

    [DocumentedExample(typeof(BundleExamples), nameof(RetryMessage))]
    public static string RetryMessage() => "Retry scheduled"; // Test marker
}

public static class RetrySamples
{
    [RetrySnippet]
    [CodeReplace("ForAttempt(2)", "ForAttempt(1)")]
    public static int Delay()
    {
        return RetryDelay.ForAttempt(3); // Third retry test case
    }
}
```
- **Documentation only.** `Usage` expands between the two direct `DocContent` attributes. Its heading appears before its paragraph because `Expand()` returns them in that order.
- **Code only.** `RetrySnippet` marks the method body, changes attempt 3 to 2, and removes the test comment. The direct `CodeReplace` after the bundle changes attempt 2 to 1. The compiled method still runs attempt 3.
- **Combined.** `DocumentedExample` adds a heading and a `DocExample` reference to the page. It also marks the annotated method as the source of that reference and removes the test comment from the extracted declaration.

The documentation and code passes can call `Expand()` separately. Return supported documentation fragments and code attributes directly. Apply page metadata such as `DocFile` on the class. Returning page metadata or another composite from `Expand()` raises an error.

Publishing `BundleExamples` with `Explain.OnlyThis` produces:  
````markdown
# Bundle Examples
The retry policy takes a one-based attempt number.  
## Usage
Use the retry policy to calculate a delay.  
The next example shows the call.  
## Code-only bundle
```csharp
return RetryDelay.ForAttempt(1);
```
## Combined bundle
```csharp
public static string RetryMessage() => "Retry scheduled";
```
````

|[◀](../K_Charts/Charts.md "Charts Reference")|[△](../ToC.md "Contents")|[▶](../M_Troubleshooting/Troubleshooting.md "Troubleshoot Publishing")|
|---|---|---|

