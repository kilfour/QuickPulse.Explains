namespace QuickPulse.Explains.Exceptions.Abstractions;

/// <summary>Base exception for errors specific to documentation generation.</summary>
public abstract class QuickPulseExplainsException : Exception
{
    /// <summary>Creates an exception with a diagnostic message.</summary>
    protected QuickPulseExplainsException(string message) : base(message) { }
    /// <summary>Creates an exception that preserves the underlying cause.</summary>
    protected QuickPulseExplainsException(string message, Exception exception) : base(message, exception) { }

    /// <summary>Surrounds a diagnostic with the QuickPulse.Explains banner.</summary>
    protected static string FormatMessage(string message)
        =>
@$"
-------------------------
-- QuickPulse.Explains --
-------------------------
{message}
-------------------------";
}
