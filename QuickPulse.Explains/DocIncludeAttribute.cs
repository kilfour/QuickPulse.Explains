using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>Inserts the documentation of another type at this position.</summary>
/// <remarks>
/// The included type can omit <see cref="DocFileAttribute"/>. Set <c>noHeader</c> to omit its heading.
/// Includes may be nested, but a cycle causes composition to fail.
/// </remarks>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocIncludeAttribute(Type includedDoc, bool noHeader = false) : DocFragmentAttribute
{
    /// <summary>Type whose documentation fragments are inserted here.</summary>
    public Type Included { get; } = includedDoc;
    /// <summary>Whether to omit the included type’s heading.</summary>
    public bool NoHeader { get; } = noHeader;
}
