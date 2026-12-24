using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>Adds plain text or Markdown followed by a Markdown line break.</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocContentAttribute(string content) : DocFragmentAttribute
{
    /// <summary>Markdown text to render.</summary>
    public string Content { get; } = content;
}
