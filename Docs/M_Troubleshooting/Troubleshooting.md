# Troubleshoot Publishing

|[◀](../L_CustomAttributes/CustomAttributes.md "Custom Attributes Reference")|[△](../ToC.md "Contents")|▶|
|---|---|---|

Start with the type, member, or path named in the error. The compiled examples below trigger four publishing failures through the public API:  
```csharp
using QuickPulse.Explains;

namespace QuickPulse.Explains.Tests.BookExamples.Failures
{
    [DocFile]
    [DocExample(typeof(ExampleSource), nameof(ExampleSource.Delay))]
    public class UnmarkedExample;

    [DocFile]
    [DocExample(typeof(ExampleSource), nameof(ExampleSource.Retry))]
    public class EmptyReplacement;

    public static class ExampleSource
    {
        public static int Delay() => 4;

        [CodeExample]
        [CodeReplace("", "retry")]
        public static string Retry() => "retry";
    }

    [DocFile]
    [DocInclude(typeof(SharedNotes))]
    public class CyclicPage;

    [DocInclude(typeof(CyclicPage))]
    public class SharedNotes;
}

namespace QuickPulse.Explains.Tests.BookExamples.Failures.Reserved
{
    [DocFile]
    public class ToC;
}
```
## The example exists, but Explains cannot find it
`Explain.OnlyThis<UnmarkedExample>` throws `CodeExampleNotFoundException`:  
```text
-------------------------
-- QuickPulse.Explains --
-------------------------
Code Example not found.
Looking for: 'QuickPulse.Explains.Tests.BookExamples.Failures.ExampleSource.Delay'.
-------------------------
```
Here, `Delay` is a real method. Add `CodeExample` to publish its declaration or `CodeSnippet` to publish its body. If the member is already marked, check the source type and the member name in `DocExample`.  
## A replacement search string is empty
`Explain.OnlyThis<EmptyReplacement>` throws `EmptyStringUsedInCodeReplaceAttributeException`:  
```text
-------------------------
-- QuickPulse.Explains --
-------------------------
Empty string used in CodeReplaceAttribute at 'QuickPulse.Explains.Tests.BookExamples.Failures.ExampleSource.Retry'.
-------------------------
```
Supply the literal text to search for as the first argument. An empty second argument removes a match, and `CodeRemove` expresses that directly.  
## Two sections include each other
`Explain.OnlyThis<CyclicPage>` throws `InvalidOperationException` and lists the cycle:  
```text
A documentation include cycle was found: QuickPulse.Explains.Tests.BookExamples.Failures.CyclicPage -> QuickPulse.Explains.Tests.BookExamples.Failures.SharedNotes -> QuickPulse.Explains.Tests.BookExamples.Failures.CyclicPage.
```
Break the cycle by removing one of the includes or by moving the shared text into a separate type that both pages can include.  
## A page conflicts with ToC.md
`Explain.These<ToC>` throws `InvalidOperationException` before writing any pages:  
```text
Output path 'ToC.md' is shared by the table of contents and QuickPulse.Explains.Tests.BookExamples.Failures.Reserved.ToC.
```
Rename the root-level page class to give it a unique output filename. `DocFileHeader` changes the visible heading while the class name supplies the filename.  

|[◀](../L_CustomAttributes/CustomAttributes.md "Custom Attributes Reference")|[△](../ToC.md "Contents")|▶|
|---|---|---|

