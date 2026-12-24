using QuickPulse.Arteries;
using QuickPulse.Explains.Monastery.Writings;

namespace QuickPulse.Explains.Monastery;

internal static class TheScribe
{
    private static readonly AsyncLocal<Func<string, IArtery>?> _override = new();

    public static Func<string, IArtery> GetArtery
    {
        get => _override.Value ?? (a => FileLog.Write(a));
        set => _override.Value = value;
    }

    public static void Print(string filename, Book book) =>
        Signal.From<Book>(Scriptorium.Book)
            .SetArtery(GetArtery(filename))
            .Pulse(book);

    public static void Publish(string path, Book book)
    {
        const string contentsPath = "ToC.md";
        var owners = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [contentsPath] = "the table of contents"
        };
        foreach (var page in book.Pages)
        {
            var owner = page.SourceType?.FullName ?? page.Explanation.HeaderText;
            if (!owners.TryAdd(page.Path, owner))
                throw new InvalidOperationException(
                    $"Output path '{page.Path}' is shared by {owners[page.Path]} and {owner}.");
        }

        foreach (var page in book.Pages)
        {
            var artery = GetArtery(Path.Combine(path, page.Path));
            Signal.From<SinglePage>(Scriptorium.SinglePage)
                .SetArtery(artery)
                .Pulse(new SinglePage(page, book.Inclusions, book.Examples));
        }
        Signal.From<Chronicle>(Scriptorium.TableOfContent)
            .SetArtery(GetArtery(Path.Combine(path, contentsPath)))
            .Pulse(book.Pages.Select(a => new Chronicle(a.Explanation.HeaderText, a.Path)));
    }
}
