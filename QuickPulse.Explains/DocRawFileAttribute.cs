using System.Runtime.CompilerServices;
using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>Inserts a file as Markdown without a code fence. Relative paths start at the declaring source file’s directory.</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocRawFileAttribute(
    string filename,
    [CallerFilePath] string path = "") : DocFragmentAttribute
{
    /// <summary>File to include, resolved relative to the declaring source file.</summary>
    public string Filename { get; } = filename;
    /// <summary>Path of the source file where the attribute was applied.</summary>
    public string Path { get; } = path;
}

