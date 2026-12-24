using QuickPulse.Explains.Monastery.Writings;

namespace QuickPulse.Explains.Monastery;

internal record SinglePage(
    Page Page,
    IReadOnlyCollection<Inclusion> Inclusions,
    IReadOnlyCollection<Example> Examples)
        : Reference(Inclusions, Examples);
