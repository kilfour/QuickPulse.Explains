using QuickPulse.Explains.Tests.BookExamples.ServiceReference;
using QuickPulse.Explains.Tests.BookExamples.ServiceReference.Topics;

namespace QuickPulse.Explains.Tests.Documentation.E_ReferenceAndData;

[DocFile]
[DocFileHeader("Build a Reference Index and Chart Tested Data")]
[DocContent("""
Use `DocTable` to build a linked index of pages or to display rows from a static member. This example does both: the index points to the response-time report and its sampling method, and the report shows its data as a table and two charts.
""")]
[DocCodeFile("ReferencePages.cs", "csharp")]
[DocContent("In your documentation runner, import `QuickPulse.Explains` and the namespace containing `ReferenceIndex`. Publish the index and its topic pages together:")]
[DocExample(typeof(ReferenceAndData), nameof(Publish))]
[DocHeader("Build the linked index")]
[DocContent("""
On `ReferenceIndex`, `DocTable("Topics", ...)` finds the `DocFile` classes in the child namespace `Topics`. The first column links to each page and uses its title as the default label. Each topic supplies the second column with `DocColumn`.

The generated `ReferenceIndex.md` contains:
""")]
[DocCodeFile("ReferenceIndex.expected.md", "markdown")]
[DocHeader("Publish three views of the same data")]
[DocContent("""
On `ResponseTimes`, all three attributes read `Samples`. Each sample supplies a minute and the elapsed milliseconds for that request. The table uses those tuple names as headers. The line chart shows how response times change, and the bar chart makes the individual minutes easy to compare. Both charts use the same vertical scale.

The generated `Topics/ResponseTimes.md` contains a Markdown table and two Mermaid diagrams:
""")]
[DocCodeFile("ResponseTimes.expected.md", "markdown")]
public class ReferenceAndData
{
    [Fact]
    public void Samples_measure_elapsed_milliseconds_in_minute_order() =>
        Assert.Equal([(1, 80), (2, 52), (3, 64)], ResponseTimes.Samples);

    [Fact]
    public void Publishes_the_linked_index_and_report_shown_in_the_book()
    {
        var outputDirectory = Directory.CreateTempSubdirectory("explains-reference-");
        try
        {
            Publish(outputDirectory.FullName);

            var index = File.ReadAllText(Path.Combine(outputDirectory.FullName, "ReferenceIndex.md"));
            var report = File.ReadAllText(Path.Combine(outputDirectory.FullName, "Topics", "ResponseTimes.md"));
            PublishedExample.AssertMarkdownText(index, "ReferenceIndex.expected.md");
            PublishedExample.AssertMarkdownText(report, "ResponseTimes.expected.md");
            Assert.True(File.Exists(Path.Combine(outputDirectory.FullName, "Topics", "SamplingMethod.md")));
        }
        finally
        {
            outputDirectory.Delete(recursive: true);
        }
    }

    [CodeSnippet]
    private static void Publish(string outputDirectory)
    {
        Explain.These<ReferenceIndex>(outputDirectory, navigation: false);
    }
}
