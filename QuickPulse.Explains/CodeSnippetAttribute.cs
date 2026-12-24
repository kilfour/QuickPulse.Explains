using System.Runtime.CompilerServices;

namespace QuickPulse.Explains;

/// <summary>Extracts a method or constructor body, a field initializer, or a property expression, initializer or getter body.</summary>
/// <remarks>
/// For complete declarations, including classes and structs, use <see cref="CodeExampleAttribute"/>.
/// </remarks>
[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Struct |
    AttributeTargets.Method |
    AttributeTargets.Constructor |
    AttributeTargets.Property |
    AttributeTargets.Field,
    AllowMultiple = false)]
public class CodeSnippetAttribute(
    [CallerFilePath] string file = "",
    [CallerLineNumber] int line = 0) : Abstractions.CodeAttribute
{
    /// <summary>Source file containing the marker, captured at the call site.</summary>
    public string File { get; } = file;
    /// <summary>One-based source line of the marker.</summary>
    public int Line { get; } = line;
}

