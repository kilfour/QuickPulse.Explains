namespace QuickPulse.Explains.Formatters;

/// <summary>Applies an <see cref="ICodeFormatter"/> to an extracted example or snippet.</summary>
/// <remarks>
/// Supply a concrete formatter with a public parameterless constructor. Formatters run in order after
/// text replacements and before common indentation is removed and the Markdown code fence is added.
/// </remarks>
[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Struct |
    AttributeTargets.Method |
    AttributeTargets.Constructor |
    AttributeTargets.Property |
    AttributeTargets.Field,
    AllowMultiple = true)]
public class CodeFormatAttribute(Type formatterType) : Abstractions.CodeAttribute
{
    /// <summary>Formatter to instantiate for the selected example.</summary>
    public Type FormatterType { get; } = formatterType;
}
