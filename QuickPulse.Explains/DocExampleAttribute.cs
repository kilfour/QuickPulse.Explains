using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>
/// Embeds a marked type or member. Use the member name for methods, properties and fields,
/// ".ctor" for instance constructors or ".cctor" for static constructors.
/// Only one member with the selected name may be marked.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocExampleAttribute(Type type, string methodName = "", string language = "csharp") : DocFragmentAttribute
{
    /// <summary>Type declaring the example or snippet.</summary>
    public Type SourceType { get; } = type;
    /// <summary>Fully qualified name of the selected type or member.</summary>
    public string Name { get; } = methodName == "" ? type.FullName! : type.FullName + "." + methodName;
    /// <summary>Language identifier used in the Markdown code fence.</summary>
    public string Language { get; } = language;
}

