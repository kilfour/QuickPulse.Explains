using QuickPulse.Explains.Exceptions.Abstractions;

namespace QuickPulse.Explains.Exceptions;

/// <summary>Thrown when the file referenced by <see cref="DocCodeFileAttribute"/> cannot be found.</summary>
/// <param name="filePath">Resolved path of the missing file.</param>
public class DocCodeFileNotFoundException(string filePath)
    : QuickPulseExplainsException(GetMessage(filePath))
{
    private static string GetMessage(string filePath) =>
        FormatMessage($"DocCodeFile not found at '{filePath}'.");
}
