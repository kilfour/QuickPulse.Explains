using QuickPulse.Explains.Monastery.Writings;

namespace QuickPulse.Explains.Monastery;

internal record SinglePage(
    Page Page,
    Navigation? Navigation,
    IReadOnlyCollection<Inclusion> Inclusions,
    IReadOnlyCollection<Example> Examples)
        : Reference(Inclusions, Examples);

internal record Navigation(Chronicle? Previous, Chronicle Contents, Chronicle? Next);
