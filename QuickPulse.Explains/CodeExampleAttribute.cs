using System.Runtime.CompilerServices;

namespace QuickPulse.Explains;

/// <summary>Marks a class, struct, method, constructor, property or field for extraction as a complete declaration.</summary>
/// <remarks>
/// Use <see cref="CodeSnippetAttribute"/> to extract only a body or initializer.
/// </remarks>
[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Struct |
    AttributeTargets.Method |
    AttributeTargets.Constructor |
    AttributeTargets.Property |
    AttributeTargets.Field,
    AllowMultiple = false)]
public class CodeExampleAttribute(
    [CallerFilePath] string file = "",
    [CallerLineNumber] int line = 0) : Abstractions.CodeAttribute
{
    /// <summary>Source file containing the marker, captured at the call site.</summary>
    public string File { get; } = file;
    /// <summary>One-based source line of the marker.</summary>
    public int Line { get; } = line;
}
