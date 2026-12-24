namespace QuickPulse.Explains.Monastery.Writings;

internal abstract record Reference(
    IReadOnlyCollection<Inclusion> Inclusions,
    IReadOnlyCollection<Example> Examples);