namespace QuickPulse.Explains.Tests.DocTests.TheLivingDoc;

[DocTable(nameof(Samples))]
[DocLineChart(nameof(Samples), "Response time", "Minute", "Milliseconds", 0, 100)]
public class ResponseTimes
{
    private static (int Minute, int Milliseconds)[] Samples =>
        [(1, 80), (2, 52), (3, 64), (4, 38), (5, 25)];
}
