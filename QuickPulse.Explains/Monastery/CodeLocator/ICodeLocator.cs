namespace QuickPulse.Explains.Monastery.CodeLocator;

internal interface ICodeLocator
{
    IEnumerable<string> ReadAfter(string file, int line);
}
