using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>Closes the current collapsible section before returning to ordinary content.</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocEndDetailsAttribute : DocFragmentAttribute;
