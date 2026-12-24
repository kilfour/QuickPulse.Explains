using QuickPulse.Explains.Exceptions.Abstractions;

namespace QuickPulse.Explains.Exceptions;

/// <summary>Thrown when a replacement has an empty search string.</summary>
/// <param name="name">Name of the affected example.</param>
public class EmptyStringUsedInCodeReplaceAttributeException(string name)
    : QuickPulseExplainsException(GetMessage(name))
{
    private static string GetMessage(string name) =>
        FormatMessage($"Empty string used in CodeReplaceAttribute at '{name}'.");
}
