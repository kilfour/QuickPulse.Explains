using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>
/// Declares a reference-style link label for use in documentation.
/// Generates a link definition mapping the given name to the target [DocFile], optionally to a section anchor.
/// Use the label in Markdown like [Text][Name] to reference the generated definition.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class DocLinkAttribute(Type target, string name = "", string section = "") : DocFragmentAttribute
{
    /// <summary>Reference label, defaulting to the target type’s name.</summary>
    public string Name { get; } = string.IsNullOrWhiteSpace(name) ? target.Name : name;
    /// <summary>Type of the linked document.</summary>
    public Type Target { get; } = target;
    /// <summary>Heading to link to, or an empty string for the document itself.</summary>
    public string Section { get; } = section;
}
