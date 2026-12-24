using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>Embeds literal code in a fenced Markdown block using the specified language.</summary>
/// <remarks>
/// Leading and trailing whitespace around the block is trimmed.
/// </remarks>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocCodeAttribute(string content, string language = "csharp") : DocFragmentAttribute
{
    /// <summary>Literal source text for the fenced code block.</summary>
    public string Code { get; } = content;
    /// <summary>Language identifier used in the Markdown code fence.</summary>
    public string Language { get; } = language;
}
