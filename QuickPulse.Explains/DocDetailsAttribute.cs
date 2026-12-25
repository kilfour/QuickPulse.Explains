using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>
/// Starts a collapsible section with a plain-text summary. The optional level uses the
/// same offset as DocHeader. A heading at this level or higher, the next DocDetails,
/// DocEndDetails or the end of this documentation type closes the section.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocDetailsAttribute(string summary, int level = 0) : DocFragmentAttribute
{
    /// <summary>Text displayed while the section is collapsed.</summary>
    public string Summary { get; } = summary;

    /// <summary>Offset relative to the surrounding heading depth.</summary>
    public int Level { get; } = level;

    /// <summary>Whether to display the contents initially.</summary>
    public bool Open { get; set; }
}
