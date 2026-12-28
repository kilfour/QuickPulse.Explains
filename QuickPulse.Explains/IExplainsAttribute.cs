namespace QuickPulse.Explains;

/// <summary>
/// Composes documentation and code attributes into one reusable attribute.
/// </summary>
public interface IExplainsAttribute
{
    /// <summary>
    /// Returns existing documentation and code attributes. Documentation attributes retain
    /// their relative order, as do code transformations. Forward the composite's caller file
    /// and line to any CodeExampleAttribute or CodeSnippetAttribute returned here.
    /// Return supported fragments, extraction markers, and transformations directly.
    /// Apply page metadata such as <see cref="DocFileAttribute"/> on the page itself.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The generator encounters a nested composite, an unsupported attribute, or a null result during expansion.
    /// </exception>
    IEnumerable<Attribute> Expand();
}
