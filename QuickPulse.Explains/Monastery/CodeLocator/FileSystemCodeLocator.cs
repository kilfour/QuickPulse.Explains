namespace QuickPulse.Explains.Monastery.CodeLocator;

internal class FileSystemCodeLocator : ICodeLocator
{
    public IEnumerable<string> ReadAfter(string file, int line) =>
        File.ReadLines(file).Skip(line);
}
