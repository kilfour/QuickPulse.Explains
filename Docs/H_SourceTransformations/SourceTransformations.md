# Source Extraction and Transformations Reference

|[◀](RetryExamples.md "Retry Examples")|[△](../ToC.md "Contents")|[▶](../I_ExternalFiles/ExternalFiles.md "External Files Reference")|
|---|---|---|

Chapter C published the code that xUnit ran. Sometimes the same source needs a small adjustment for display. This example reuses Chapter C's `RetryDelay` policy and publishes a complete method and a formatted property expression:  
```csharp
using QuickPulse.Explains;
using QuickPulse.Explains.Formatters;
using QuickPulse.Explains.Tests.Documentation.C_DocumentingATest;

[DocFile]
[DocExample(typeof(RetryExamples), nameof(DelayInSeconds))]
[DocExample(typeof(RetryExamples), nameof(Messages), "text")]
public class RetryExamples
{
    private const string ServiceName = "local-worker";

    [CodeExample]
    [CodeReplace("ForAttempt(3)", "ForAttempt(2)")]
    [CodeRemove(" // Third retry test case")]
    public static int DelayInSeconds()
    {
        return RetryDelay.ForAttempt(3); // Third retry test case
    }

    [CodeSnippet]
    [CodeReplace("ServiceName", "\"example-worker\"")]
    [CodeFormat(typeof(StringArrayToString))]
    public static string[] Messages => [ServiceName, "Retry scheduled"];
}
```
## Choose what to extract
`CodeExample` extracts a complete declaration from a class, struct, method, constructor, property, or field. `CodeSnippet` extracts a method or constructor body, a property expression, initializer, or getter body, or a field initializer.

Use `DocExample(typeof(Source))` to select a marked type. For a member, supply its name, usually with `nameof`. Mark only one overload per name. For constructors, use `.ctor` for an instance constructor or `.cctor` for a static constructor. Keep the original C# source available when publishing. Explains locates the declaration using the file and line captured at compile time.  
## Replace, remove, and format
`CodeReplace(from, to)` and `CodeRemove(from)` match literal text within each extracted line. In `DelayInSeconds`, the published method shows the second attempt and drops the test-case comment. The compiled method still runs the third attempt and returns four seconds.

`CodeFormat` runs after replacements and removals, before common indentation is trimmed. The built-in `StringArrayToString` emits each double-quoted string on its own line. In `Messages`, the replacement puts a quoted example service name into the extracted expression so the formatter can emit it. The compiled property still returns `local-worker` as its first entry.

To supply your own formatter, implement `ICodeFormatter` from `QuickPulse.Explains.Formatters` and give the formatter a public parameterless constructor. Its `Format` method receives the extracted lines after the text changes and returns the lines to publish.

Publishing `RetryExamples` with `Explain.OnlyThis` produces:  
````markdown
# Retry Examples
```csharp
public static int DelayInSeconds()
{
    return RetryDelay.ForAttempt(2);
}
```
```text
example-worker
Retry scheduled
```
````

|[◀](RetryExamples.md "Retry Examples")|[△](../ToC.md "Contents")|[▶](../I_ExternalFiles/ExternalFiles.md "External Files Reference")|
|---|---|---|

