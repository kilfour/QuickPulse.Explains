namespace QuickPulse.Explains;

/// <summary>Removes every occurrence of a nonempty literal from each extracted line.</summary>
/// <remarks>
/// Equivalent to <see cref="CodeReplaceAttribute"/> with an empty replacement.
/// </remarks>
[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Struct |
    AttributeTargets.Method |
    AttributeTargets.Constructor |
    AttributeTargets.Property |
    AttributeTargets.Field,
    AllowMultiple = true)]
public class CodeRemoveAttribute(string from) : CodeReplaceAttribute(from, "")
{
}
