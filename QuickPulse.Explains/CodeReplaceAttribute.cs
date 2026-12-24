namespace QuickPulse.Explains;

/// <summary>Replaces every occurrence of a nonempty literal on each extracted line. Each match is case-sensitive.</summary>
/// <remarks>
/// Extraction removes documentation attributes first. Replacements and removals run in order before formatters.
/// The renderer then removes common indentation and fences the result as Markdown.
/// </remarks>
[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Struct |
    AttributeTargets.Method |
    AttributeTargets.Constructor |
    AttributeTargets.Property |
    AttributeTargets.Field,
    AllowMultiple = true)]
public class CodeReplaceAttribute(string from, string to) : Abstractions.CodeAttribute
{
    /// <summary>Nonempty literal text to match on each line.</summary>
    public string From { get; } = from;
    /// <summary>Replacement text. An empty string removes the match.</summary>
    public string To { get; } = to;
}
