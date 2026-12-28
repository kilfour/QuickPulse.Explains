namespace QuickPulse.Explains.Tests.BookExamples.CustomAttributes;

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
