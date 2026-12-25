namespace QuickPulse.Explains.Tests.DocTests.TheLivingDoc;

[DocLineChart(nameof(Readings), "Power output", "UTC", "kW")]
[DocLineChart(nameof(InjectionLimits), "Actual injection limit", "UTC", "Flow (g/s)")]
public class EnergyProfiles
{
    private static (string Time, double Value)[] Readings =>
        [("10:00", 300), ("10:15", 600), ("10:30", 450)];

    private static ChartSeries[] InjectionLimits =>
    [
        new("Flow limit", [("10:00", 100), ("10:15", 110), ("10:30", 120)]),
        new("Gateway", [("10:00", 100), ("10:15", 110), ("10:30", 0)]),
        new("Direct sampling", [("10:00", 100), ("10:15", 0), ("10:30", 0)])
    ];
}
