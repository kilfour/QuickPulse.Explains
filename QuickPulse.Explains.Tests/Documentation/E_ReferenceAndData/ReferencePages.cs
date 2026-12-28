using QuickPulse.Explains;

namespace QuickPulse.Explains.Tests.BookExamples.ServiceReference
{
    [DocFile]
    [DocTable("Topics", "Page", ReferenceIndex.DescriptionColumn)]
    public class ReferenceIndex
    {
        public const string DescriptionColumn = "Description";
    }
}

namespace QuickPulse.Explains.Tests.BookExamples.ServiceReference.Topics
{
    [DocFile]
    [DocColumn(ReferenceIndex.DescriptionColumn, "Compare response times by minute.")]
    [DocTable(nameof(Samples))]
    [DocLineChart(nameof(Samples), "Response time by minute", "Minute", "Milliseconds", 0, 100)]
    [DocBarChart(nameof(Samples), "Response time by minute", "Minute", "Milliseconds", 0, 100)]
    public class ResponseTimes
    {
        private static readonly (int Minute, int Started, int Finished)[] Requests =
            [(1, 100, 180), (2, 200, 252), (3, 300, 364)];

        public static (int Minute, int Milliseconds)[] Samples =>
            Requests.Select(request => (request.Minute, request.Finished - request.Started)).ToArray();
    }

    [DocFile]
    [DocColumn(ReferenceIndex.DescriptionColumn, "See how response times are calculated.")]
    [DocContent("Subtract each request's start time from its finish time.")]
    public class SamplingMethod;
}
