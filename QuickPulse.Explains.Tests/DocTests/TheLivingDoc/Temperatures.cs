namespace QuickPulse.Explains.Tests.DocTests.TheLivingDoc;

[DocTable(nameof(Results))]
[DocTable(nameof(Readings), "Time (UTC)", "°C", NullValue = "—")]
public class Temperatures
{
    internal static (string UTC, int? Celsius)[] Readings =>
        [("10:00", -5), ("10:15", 0), ("10:30", 10), ("10:45", null)];

    private static IEnumerable<object> Results =>
        Readings.Where(r => r.Celsius.HasValue).Select((r, index) => new
        {
            Index = index,
            r.UTC,
            r.Celsius,
            Fahrenheit = r.Celsius * 9m / 5 + 32,
            BelowFreezing = r.Celsius < 0
        });
}
