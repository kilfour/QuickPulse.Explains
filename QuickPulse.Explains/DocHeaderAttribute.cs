using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>
/// Inserts a Markdown header into the generated documentation at the current context level.
/// The optional level offset allows fine-tuning of the header depth relative to the surrounding structure,
/// enabling nested sections or subheaders within a [DocFile] or method documentation block.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocHeaderAttribute(string header, int level = 0) : DocFragmentAttribute
{
    /// <summary>Heading text without Markdown heading markers.</summary>
    public string Header { get; } = header;
    /// <summary>Offset added to the surrounding heading depth.</summary>
    public int Level { get; } = level;
}
