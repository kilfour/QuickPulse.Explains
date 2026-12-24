using QuickPulse.Explains.Monastery.Fragments;

namespace QuickPulse.Explains.Monastery.Writings;

internal record Explanation(string HeaderText, IReadOnlyList<Fragment> Fragments);
