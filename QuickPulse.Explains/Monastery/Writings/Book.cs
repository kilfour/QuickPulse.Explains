namespace QuickPulse.Explains.Monastery.Writings;

internal record Book(
    IReadOnlyCollection<Page> Pages,
    IReadOnlyCollection<Inclusion> Inclusions,
    IReadOnlyCollection<Example> Examples)
        : Reference(Inclusions, Examples);
