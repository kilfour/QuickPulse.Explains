using QuickPulse.Explains.Tests.BookExamples.CustomAttributes;

namespace QuickPulse.Explains.Tests.Documentation.L_CustomAttributes;

[DocFile]
[DocFileHeader("Custom Attributes Reference")]
[DocContent("""
Implement `IExplainsAttribute` to reuse a group of documentation fragments, code attributes, or both. `Expand()` returns the attributes to apply. These three bundles share the same interface:
""")]
[DocCodeFile("BundleAttributes.cs", "csharp", skipLines: 2)]
[DocHeader("Forward the file and line for extraction")]
[DocContent("""
When a bundle returns `CodeSnippetAttribute` or `CodeExampleAttribute`, capture **both** `CallerFilePath` and `CallerLineNumber` in the bundle constructor and pass both to the extraction marker, as `RetrySnippet` and `DocumentedExample` do above. They identify where the custom attribute was applied. If you leave them out when constructing the marker inside `Expand()`, its caller defaults point to the construction inside `Expand()`, in this case in `BundleAttributes.cs`, instead of the annotated source in `BundleExamples.cs`.
""")]
[DocHeader("Apply the bundles and see the expansion order")]
[DocCodeFile("BundleExamples.cs", "csharp", skipLines: 2)]
[DocContent("""
- **Documentation only.** `Usage` expands between the two direct `DocContent` attributes. Its heading appears before its paragraph because `Expand()` returns them in that order.
- **Code only.** `RetrySnippet` marks the method body, changes attempt 3 to 2, and removes the test comment. The direct `CodeReplace` after the bundle changes attempt 2 to 1. The compiled method still runs attempt 3.
- **Combined.** `DocumentedExample` adds a heading and a `DocExample` reference to the page. It also marks the annotated method as the source of that reference and removes the test comment from the extracted declaration.

The documentation and code passes can call `Expand()` separately. Return supported documentation fragments and code attributes directly. Apply page metadata such as `DocFile` on the class. Returning page metadata or another composite from `Expand()` raises an error.

Publishing `BundleExamples` with `Explain.OnlyThis` produces:
""")]
[DocCodeFile("BundleExamples.expected.md", "markdown")]
public class CustomAttributes
{
    [Fact]
    public void The_compiled_examples_run_with_their_original_values()
    {
        Assert.Equal(4, RetrySamples.Delay());
        Assert.Equal("Retry scheduled", BundleExamples.RetryMessage());
    }

    [Fact]
    public void Publishes_the_expanded_fragments_and_code_shown_in_the_book() =>
        PublishedExample.AssertMarkdown(Explain.OnlyThis<BundleExamples>, "BundleExamples.expected.md");
}
