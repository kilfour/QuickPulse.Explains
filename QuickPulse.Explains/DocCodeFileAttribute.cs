using System.Runtime.CompilerServices;
using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>Embeds a file in a fenced code block. Relative paths start at the declaring source file’s directory.</summary>
/// <remarks>
/// Set <c>skipLines</c> to omit leading lines. Set <c>numberOfLines</c> to limit the remaining lines,
/// or leave it at <c>-1</c> to include the rest of the file.
/// </remarks>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocCodeFileAttribute(
    string filename,
    string language = "",
    int skipLines = 0,
    int numberOfLines = -1,
    [CallerFilePath] string path = "") : DocFragmentAttribute
{
    /// <summary>File to include, resolved relative to the declaring source file.</summary>
    public string Filename { get; } = filename;
    /// <summary>Language identifier used in the Markdown code fence.</summary>
    public string Language { get; } = language;
    /// <summary>Number of leading lines to omit.</summary>
    public int SkipLines { get; } = skipLines;
    /// <summary>Maximum lines to include after skipping, or null for all remaining lines.</summary>
    public int? NumberOfLines { get; } = numberOfLines == -1 ? null : numberOfLines;
    /// <summary>Path of the source file where the attribute was applied.</summary>
    public string Path { get; } = path;
}
