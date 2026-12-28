namespace QuickPulse.Explains.Tests.Documentation.C_DocumentingATest;

[DocFile]
[DocFileHeader("Turn a Test into a Documented Example")]
[DocContent("""
Suppose your app doubles the delay after each retry. You want the docs to show the policy, how to call it, and the result for the third retry. This listing uses `DocCodeFile` to show the compiled test's source with its attributes visible:
""")]
[DocCodeFile("RetryDelayExample.cs", "csharp", skipLines: 2)]
[DocContent("""
The class-level `DocExample(typeof(RetryDelay))` points to the type marked with `CodeExample`, so it publishes the complete declaration. The `DocExample` on the test points to `ThirdRetry` by name. That helper is marked with `CodeSnippet`, so the generator publishes its body.

xUnit runs `The_third_retry_waits_four_seconds`, which calls that same helper. `DocCode` displays `ExpectedResult`, the value the test asserts. The three attributes produce these blocks in order:
""")]
[DocInclude(typeof(RetryDelayExample), noHeader: true)]
public class DocumentingATest
{
    [Fact]
    public void Publishes_the_declaration_snippet_and_result_shown_in_the_book()
    {
        var markdown = PublishedExample.ReadMarkdown(Explain.OnlyThis<DocumentingATest>);
        Assert.Contains(
            """
                [Fact]
                [DocExample(typeof(RetryDelayExample), nameof(ThirdRetry))]
                [DocCode(ExpectedResult, "text")]
            """, markdown);
        Assert.Contains(
            """
            ```csharp
            public static class RetryDelay
            {
                public static int ForAttempt(int attempt) => 1 << (attempt - 1);
            }
            ```
            """, markdown);
        Assert.Contains(
            """
            ```csharp
            var delay = RetryDelay.ForAttempt(3);
            return $"{delay} seconds";
            ```
            """, markdown);
        Assert.Contains(
            """
            ```text
            4 seconds
            ```
            """, markdown);
    }

}
