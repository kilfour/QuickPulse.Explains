
using System.Text.RegularExpressions;

namespace QuickPulse.Explains.Formatters;

/// <summary>Extracts double-quoted strings from source lines, one match per output line.</summary>
/// <remarks>Escapes are preserved. Lines without matches produce no output.</remarks>
public class StringArrayToString : ICodeFormatter
{
    /// <inheritdoc/>
    public IEnumerable<string> Format(IEnumerable<string> lines)
    {
        var re = new Regex("\"((?:\\\\.|[^\"\\\\])*)\"", RegexOptions.Compiled);
        foreach (var line in lines)
            foreach (Match m in re.Matches(line))
                yield return m.Groups[1].Value;
    }
}

