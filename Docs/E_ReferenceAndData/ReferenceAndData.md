# Build a Reference Index and Chart Tested Data

|[◀](../D_Publishing/Publishing.md "Choose How to Publish")|[△](../ToC.md "Contents")|[▶](../F_PageStructure/PageStructure.md "Page Structure Reference")|
|---|---|---|

Use `DocTable` to build a linked index of pages or to display rows from a static member. This example does both: the index points to the response-time report and its sampling method, and the report shows its data as a table and two charts.  
```csharp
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
```
In your documentation runner, import `QuickPulse.Explains` and the namespace containing `ReferenceIndex`. Publish the index and its topic pages together:  
```csharp
Explain.These<ReferenceIndex>(outputDirectory, navigation: false);
```
## Build the linked index
On `ReferenceIndex`, `DocTable("Topics", ...)` finds the `DocFile` classes in the child namespace `Topics`. The first column links to each page and uses its title as the default label. Each topic supplies the second column with `DocColumn`.

The generated `ReferenceIndex.md` contains:  
```markdown
# Reference Index
| Page| Description |
| -| - |
| [Response Times](Topics/ResponseTimes.md)| Compare response times by minute. |
| [Sampling Method](Topics/SamplingMethod.md)| See how response times are calculated. |
```
## Publish three views of the same data
On `ResponseTimes`, all three attributes read `Samples`. Each sample supplies a minute and the elapsed milliseconds for that request. The table uses those tuple names as headers. The line chart shows how response times change, and the bar chart makes the individual minutes easy to compare. Both charts use the same vertical scale.

The generated `Topics/ResponseTimes.md` contains a Markdown table and two Mermaid diagrams:  
````markdown
# Response Times

| Minute | Milliseconds |
|---:|---:|
| 1 | 80 |
| 2 | 52 |
| 3 | 64 |

```mermaid
xychart-beta
    title "Response time by minute"
    x-axis "Minute" [1, 2, 3]
    y-axis "Milliseconds" 0 --> 100
    line [80, 52, 64]
```
```mermaid
xychart-beta
    title "Response time by minute"
    x-axis "Minute" [1, 2, 3]
    y-axis "Milliseconds" 0 --> 100
    bar [80, 52, 64]
```
````

|[◀](../D_Publishing/Publishing.md "Choose How to Publish")|[△](../ToC.md "Contents")|[▶](../F_PageStructure/PageStructure.md "Page Structure Reference")|
|---|---|---|

