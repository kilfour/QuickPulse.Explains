namespace QuickPulse.Explains.Tests.DocTests.TheLivingDoc;

[DocBarChart(nameof(ReadingAvailability), "Reading availability", "UTC", "Available", 0, 1)]
[DocBarChart(nameof(IntervalAvailability), "Interval availability", "UTC", "Available", 0, 1)]
public class Availability
{
    private static (string Time, double Available)[] ReadingAvailability =>
        [("10:00", 1), ("10:15", 0), ("10:30", 1), ("10:45", 1)];

    private static ChartSeries[] IntervalAvailability =>
    [
        new("LeftHours", [("10:00", 1), ("10:15", 0), ("10:30", 1)]),
        new("RightHours", [("10:00", 0), ("10:15", 1), ("10:30", 1)]),
        new("TrapezoidalHours", [("10:00", 0), ("10:15", 0), ("10:30", 1)])
    ];
}
