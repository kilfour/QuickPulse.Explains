
namespace QuickPulse.Explains.Formatters;

/// <summary>Transforms source lines for a code example or snippet.</summary>
/// <remarks>Formatters selected by <see cref="CodeFormatAttribute"/> need a public parameterless constructor.</remarks>
public interface ICodeFormatter
{
    /// <summary>Transforms the lines in display order.</summary>
    /// <param name="lines">Extracted lines after replacements and any preceding formatters.</param>
    /// <returns>Lines for the next formatter or the final indentation adjustment.</returns>
    IEnumerable<string> Format(IEnumerable<string> lines);
}
