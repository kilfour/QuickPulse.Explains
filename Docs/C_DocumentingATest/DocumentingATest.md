# Turn a Test into a Documented Example

|[◀](../B_SharingContent/SharingContent.md "Sharing Content")|[△](../ToC.md "Contents")|[▶](../D_Publishing/Publishing.md "Choose How to Publish")|
|---|---|---|

Suppose your app doubles the delay after each retry. You want the docs to show the policy, how to call it, and the result for the third retry. This listing uses `DocCodeFile` to show the compiled test's source with its attributes visible:  
```csharp
using QuickPulse.Explains;
using Xunit;

[DocExample(typeof(RetryDelay))]
public class RetryDelayExample
{
    private const string ExpectedResult = "4 seconds";

    [Fact]
    [DocExample(typeof(RetryDelayExample), nameof(ThirdRetry))]
    [DocCode(ExpectedResult, "text")]
    public void The_third_retry_waits_four_seconds() =>
        Assert.Equal(ExpectedResult, ThirdRetry());

    [CodeSnippet]
    private static string ThirdRetry()
    {
        var delay = RetryDelay.ForAttempt(3);
        return $"{delay} seconds";
    }
}

[CodeExample]
public static class RetryDelay
{
    public static int ForAttempt(int attempt) => 1 << (attempt - 1);
}
```
The class-level `DocExample(typeof(RetryDelay))` points to the type marked with `CodeExample`, so it publishes the complete declaration. The `DocExample` on the test points to `ThirdRetry` by name. That helper is marked with `CodeSnippet`, so the generator publishes its body.

xUnit runs `The_third_retry_waits_four_seconds`, which calls that same helper. `DocCode` displays `ExpectedResult`, the value the test asserts. The three attributes produce these blocks in order:  
```csharp
public static class RetryDelay
{
    public static int ForAttempt(int attempt) => 1 << (attempt - 1);
}
```
```csharp
var delay = RetryDelay.ForAttempt(3);
return $"{delay} seconds";
```
```text
4 seconds
```

|[◀](../B_SharingContent/SharingContent.md "Sharing Content")|[△](../ToC.md "Contents")|[▶](../D_Publishing/Publishing.md "Choose How to Publish")|
|---|---|---|

