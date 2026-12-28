## Quickstart
Generate your first Markdown page from a C# class. In your .NET project, install QuickPulse.Explains:

```sh
dotnet add package QuickPulse.Explains
```

Add a class marked with `DocFile`:  
```csharp
using QuickPulse.Explains;

[DocFile]
public class ReleaseNotes;
```
In your documentation runner, import `QuickPulse.Explains` and the namespace containing `ReleaseNotes`. Set `outputPath` to `ReleaseNotes.md` and call:  
```csharp
Explain.OnlyThis<ReleaseNotes>(outputPath);
```
The generator turns the class name into a title. This is the entire file:  
```markdown
# Release Notes
```
## Sharing Content
Use `DocInclude` to reuse a section across pages. Here, `ProjectGuide` pulls in
`ReleaseChecklist` beneath its own heading. The checklist can be shared without
marking it as a standalone page.  
```csharp
using QuickPulse.Explains;

[DocFile]
public class ProjectGuide
{
    [DocHeader("Before you publish")]
    [DocInclude(typeof(ReleaseChecklist))]
    public void BeforePublishing() { }
}

public class ReleaseChecklist
{
    [DocHeader("Run the tests")]
    public void RunTheTests() { }
}
```
Publish the guide with the same API as in the quickstart:  
```csharp
Explain.OnlyThis<ProjectGuide>(outputPath);
```
The generated page contains the host heading, the included title, and the checklist heading:  
```markdown
# Project Guide
## Before you publish
## Release Checklist
### Run the tests
```
## Turn a Test into a Documented Example
Suppose your app doubles the delay after each retry. You want the docs to show the policy, how to call it, and the result for the third retry. This listing uses `DocCodeFile` to show the compiled test's source with its attributes visible:  
```csharp
using QuickPulse.Explains;
using Xunit;

[DocExample(typeof(RetryDelay))]
public class RetryDelayExample
{
    private const string ExpectedResult = "4 seconds";

    [Fact]
    [DocExample(typeof(RetryDelayExample), nameof(ThirdRetry))]
    [DocCode(ExpectedResult, "text")]
    public void The_third_retry_waits_four_seconds() =>
        Assert.Equal(ExpectedResult, ThirdRetry());

    [CodeSnippet]
    private static string ThirdRetry()
    {
        var delay = RetryDelay.ForAttempt(3);
        return $"{delay} seconds";
    }
}

[CodeExample]
public static class RetryDelay
{
    public static int ForAttempt(int attempt) => 1 << (attempt - 1);
}
```
The class-level `DocExample(typeof(RetryDelay))` points to the type marked with `CodeExample`, so it publishes the complete declaration. The `DocExample` on the test points to `ThirdRetry` by name. That helper is marked with `CodeSnippet`, so the generator publishes its body.

xUnit runs `The_third_retry_waits_four_seconds`, which calls that same helper. `DocCode` displays `ExpectedResult`, the value the test asserts. The three attributes produce these blocks in order:  
```csharp
public static class RetryDelay
{
    public static int ForAttempt(int attempt) => 1 << (attempt - 1);
}
```
```csharp
var delay = RetryDelay.ForAttempt(3);
return $"{delay} seconds";
```
```text
4 seconds
```
## Choose How to Publish
Use the same documentation classes to write a single page, a combined book, or a folder of linked pages. This example starts at `Handbook`. Its namespace contains the root page, and the child namespace `Topics` contains `Setup`.  
```csharp
using QuickPulse.Explains;

namespace QuickPulse.Explains.Tests.BookExamples.Handbook
{
    [DocFile]
    public class Handbook
    {
        [DocHeader("Before you begin")]
        public void BeforeYouBegin() { }
    }
}

namespace QuickPulse.Explains.Tests.BookExamples.Handbook.Topics
{
    [DocFile]
    public class Setup
    {
        [DocHeader("Install the package")]
        public void InstallThePackage() { }
    }
}
```
In your documentation runner, import `QuickPulse.Explains` and the namespace that contains `Handbook`. These calls write all three versions under `outputDirectory`:  
```csharp
Explain.OnlyThis<Handbook>(Path.Combine(outputDirectory, "Handbook.md"));
Explain.This<Handbook>(Path.Combine(outputDirectory, "Book.md"));
Explain.These<Handbook>(Path.Combine(outputDirectory, "Site"));
```
### One page with OnlyThis
`OnlyThis<Handbook>` writes just the selected page and any sections it explicitly includes. This fixture has no includes, so `Handbook.md` contains only the handbook:  
```markdown
# Handbook
## Before you begin
```
### One book with This
`This<Handbook>` also discovers pages in the root namespace and its descendants. It writes one file, `Book.md`. The child namespace puts `Setup` one heading level below `Handbook`:  
```markdown
# Handbook
## Before you begin
## Setup
### Install the package
```
### A folder of linked pages with These
`These<Handbook>` writes one file per page. The child namespace becomes a subfolder, and each page starts at heading level one. The contents file, `Site/ToC.md`, lists the pages in navigation order:  
```markdown
- [Handbook](Handbook.md)
  - [Setup](Topics/Setup.md)
```
On each page, ◀ goes to the previous page, △ goes to the contents, and ▶ goes to the next page. The first page, `Site/Handbook.md`, has no previous page:  
```markdown
# Handbook

|◀|[△](ToC.md "Contents")|[▶](Topics/Setup.md "Setup")|
|---|---|---|

## Before you begin

|◀|[△](ToC.md "Contents")|[▶](Topics/Setup.md "Setup")|
|---|---|---|
```
The last page, `Site/Topics/Setup.md`, links back up one directory to the handbook and the contents. Its next arrow has no link:  
```markdown
# Setup

|[◀](../Handbook.md "Handbook")|[△](../ToC.md "Contents")|▶|
|---|---|---|

## Install the package

|[◀](../Handbook.md "Handbook")|[△](../ToC.md "Contents")|▶|
|---|---|---|
```
## Build a Reference Index and Chart Tested Data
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
### Build the linked index
On `ReferenceIndex`, `DocTable("Topics", ...)` finds the `DocFile` classes in the child namespace `Topics`. The first column links to each page and uses its title as the default label. Each topic supplies the second column with `DocColumn`.

The generated `ReferenceIndex.md` contains:  
```markdown
# Reference Index
| Page| Description |
| -| - |
| [Response Times](Topics/ResponseTimes.md)| Compare response times by minute. |
| [Sampling Method](Topics/SamplingMethod.md)| See how response times are calculated. |
```
### Publish three views of the same data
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
## Page Structure Reference
A page has a class-level title and an ordered body of headings, prose, and code. These two classes show the default title and a page with an explicit title and body:  
```csharp
using QuickPulse.Explains;

[DocFile]
public class PublishOutputTests;

[DocFile]
[DocFileHeader("Choose an output path")]
[DocContent("Keep generated Markdown in the **docs** folder.")]
[DocHeader("Prepare the folder")]
[DocCode("mkdir -p docs", "sh")]
public class BookOutput
{
    [DocHeader("Set the filename")]
    [DocContent("Pass this path to your publishing call.")]
    [DocHeader("C# example", level: 1)]
    [DocCode("var outputPath = \"docs/book.md\";")]
    public void SetFilename() { }
}
```
### Page markers and titles
`[DocFile]` marks a class for publishing. Put it once on the class.

`[DocFileHeader("Choose an output path")]` sets the page title. It also goes once on the class. Supply the title text and the renderer adds the heading markers. With no override, Explains derives the title from the class name and removes a trailing `Test` or `Tests`.

Publishing `PublishOutputTests` with `Explain.OnlyThis` produces:  
```markdown
# Publish Output
```
### Headings, prose, and code
Use these attributes on the class or its methods. You can apply each more than once.

- `DocHeader(text, level: 0)` adds a heading at the current body level. In a standalone page, the body starts at `##`. The offset is relative to that level, so `level: 1` yields `###`.
- `DocContent(text)` writes plain text or Markdown and adds a Markdown line break. The bold text in this example comes directly from the attribute.
- `DocCode(content, language: "csharp")` fences literal code. Set `language` for another language, as the shell example does. The renderer trims whitespace around the block.

Publishing `BookOutput` with `Explain.OnlyThis` produces the class-level fragments followed by the method-level fragments:  
````markdown
# Choose an output path
Keep generated Markdown in the **docs** folder.  
## Prepare the folder
```sh
mkdir -p docs
```
## Set the filename
Pass this path to your publishing call.  
### C# example
```csharp
var outputPath = "docs/book.md";
```
````
## Includes and Links Reference
Two deployment guides reuse the same retry checklist. The checklist includes links to a third page, so each guide needs link definitions relative to its own location.  
```csharp
using QuickPulse.Explains;

namespace QuickPulse.Explains.Tests.BookExamples.Deployment
{
    [DocFile]
    [DocInclude(typeof(DeploymentNotes))]
    public class DeploymentGuide;

    [DocInclude(typeof(RetryNotes), noHeader: true)]
    public class DeploymentNotes;

    [DocHeader("Retry checklist")]
    [DocContent("Review the [retry settings][Retries] or open the [settings page][DeploymentSettings].")]
    [DocLink(typeof(Reference.DeploymentSettings), "Retries", section: "Retry settings")]
    [DocLink(typeof(Reference.DeploymentSettings))]
    public class RetryNotes;
}

namespace QuickPulse.Explains.Tests.BookExamples.Deployment.Operations
{
    [DocFile]
    public class OnCallGuide
    {
        [DocHeader("During an incident")]
        [DocInclude(typeof(DeploymentNotes), noHeader: true)]
        public void DuringAnIncident() { }
    }
}

namespace QuickPulse.Explains.Tests.BookExamples.Deployment.Reference
{
    [DocFile]
    [DocHeader("Retry settings")]
    [DocContent("Set the maximum number of retry attempts.")]
    public class DeploymentSettings;
}
```
Publish both guides and the settings page together. This example turns off page navigation so the output shows the links contributed by the shared content:  
```csharp
Explain.These<DeploymentGuide>(outputDirectory, navigation: false);
```
### Include shared content
`DocInclude(typeof(DeploymentNotes))` inserts the type's documentation and its title. The included type can omit `DocFile` when it serves only as shared content. Apply `DocInclude` to a class or a method, and repeat it to insert multiple sections.

Here, `DeploymentNotes` includes `RetryNotes`, which makes this a nested include. `noHeader: true` suppresses the title of that included type while keeping its body, including any explicit headings. Heading depth still reflects the include context. An include cycle fails during composition.

The root `DeploymentGuide.md` keeps the **Deployment Notes** title and the explicit **Retry checklist** heading:  
```markdown
# Deployment Guide
## Deployment Notes
#### Retry checklist
Review the [retry settings][Retries] or open the [settings page][DeploymentSettings].  

[Retries]: Reference/DeploymentSettings.md#retry-settings

[DeploymentSettings]: Reference/DeploymentSettings.md
```
### Link to a page or section
Put `DocLink` on a class and refer to its label with Markdown such as `[retry settings][Retries]`. When you omit the label, it defaults to the target type's name. Omit `section` to link to the page, or supply the heading text to link to a section. In this example, `Retry settings` becomes `#retry-settings`.

The shared link definitions resolve from each published page. In `Operations/OnCallGuide.md`, the links start with `../Reference/` because the guide is one directory deeper. This guide also uses `noHeader: true` on the outer include, so **Deployment Notes** is omitted here:  
```markdown
# On Call Guide
## During an incident
#### Retry checklist
Review the [retry settings][Retries] or open the [settings page][DeploymentSettings].  

[Retries]: ../Reference/DeploymentSettings.md#retry-settings

[DeploymentSettings]: ../Reference/DeploymentSettings.md
```
Both guides link to `Reference/DeploymentSettings.md`. Its heading supplies the section named by the link:  
```markdown
# Deployment Settings
## Retry settings
Set the maximum number of retry attempts.
```
## Retry Examples
```csharp
public static int DelayInSeconds()
{
    return RetryDelay.ForAttempt(2);
}
```
```text
example-worker
Retry scheduled
```
## Source Extraction and Transformations Reference
Chapter C published the code that xUnit ran. Sometimes the same source needs a small adjustment for display. This example reuses Chapter C's `RetryDelay` policy and publishes a complete method and a formatted property expression:  
```csharp
using QuickPulse.Explains;
using QuickPulse.Explains.Formatters;
using QuickPulse.Explains.Tests.Documentation.C_DocumentingATest;

[DocFile]
[DocExample(typeof(RetryExamples), nameof(DelayInSeconds))]
[DocExample(typeof(RetryExamples), nameof(Messages), "text")]
public class RetryExamples
{
    private const string ServiceName = "local-worker";

    [CodeExample]
    [CodeReplace("ForAttempt(3)", "ForAttempt(2)")]
    [CodeRemove(" // Third retry test case")]
    public static int DelayInSeconds()
    {
        return RetryDelay.ForAttempt(3); // Third retry test case
    }

    [CodeSnippet]
    [CodeReplace("ServiceName", "\"example-worker\"")]
    [CodeFormat(typeof(StringArrayToString))]
    public static string[] Messages => [ServiceName, "Retry scheduled"];
}
```
### Choose what to extract
`CodeExample` extracts a complete declaration from a class, struct, method, constructor, property, or field. `CodeSnippet` extracts a method or constructor body, a property expression, initializer, or getter body, or a field initializer.

Use `DocExample(typeof(Source))` to select a marked type. For a member, supply its name, usually with `nameof`. Mark only one overload per name. For constructors, use `.ctor` for an instance constructor or `.cctor` for a static constructor. Keep the original C# source available when publishing. Explains locates the declaration using the file and line captured at compile time.  
### Replace, remove, and format
`CodeReplace(from, to)` and `CodeRemove(from)` match literal text within each extracted line. In `DelayInSeconds`, the published method shows the second attempt and drops the test-case comment. The compiled method still runs the third attempt and returns four seconds.

`CodeFormat` runs after replacements and removals, before common indentation is trimmed. The built-in `StringArrayToString` emits each double-quoted string on its own line. In `Messages`, the replacement puts a quoted example service name into the extracted expression so the formatter can emit it. The compiled property still returns `local-worker` as its first entry.

To supply your own formatter, implement `ICodeFormatter` from `QuickPulse.Explains.Formatters` and give the formatter a public parameterless constructor. Its `Format` method receives the extracted lines after the text changes and returns the lines to publish.

Publishing `RetryExamples` with `Explain.OnlyThis` produces:  
````markdown
# Retry Examples
```csharp
public static int DelayInSeconds()
{
    return RetryDelay.ForAttempt(2);
}
```
```text
example-worker
Retry scheduled
```
````
## External Files Reference
`DocCodeFile` displays an external file in a fenced block. `DocRawFile` inserts external Markdown into the page. Both can appear on a class or a method, and you can apply each more than once.

The attributes below appear in `Example/PublishingFiles.cs`. Explains resolves `Inputs/publish.sh` and `Inputs/notes.md` under `Example/`, the directory containing that C# file. The Markdown can be written to a different directory. Keep the input files at their caller-relative paths when publishing.  
```csharp
using QuickPulse.Explains;

[DocFile]
public class PublishingFiles
{
    [DocHeader("Publishing commands")]
    [DocCodeFile("Inputs/publish.sh", "sh", skipLines: 2, numberOfLines: 2)]
    [DocRawFile("Inputs/notes.md")]
    public void PublishingCommands() { }
}
```
### Select a line range
Here is the complete `Example/Inputs/publish.sh` input:  
```sh
#!/usr/bin/env sh
set -eu
dotnet build QuickPulse.Explains.WriteDocs
dotnet run --project QuickPulse.Explains.WriteDocs --no-build
echo "Documentation generated"
```
`skipLines: 2` skips the shebang and `set -eu`. `numberOfLines: 2` takes the next two lines and leaves the final `echo` out of the page. If you omit the count, Explains takes all remaining lines. The language argument sets the fence label and defaults to an unlabeled fence.  
### Insert Markdown directly
Here is the `Example/Inputs/notes.md` input. Its heading and list become part of the output page:  
```markdown
### After publishing

- Open `docs/book.md` and review the generated changes.
```
Publishing `PublishingFiles` with `Explain.OnlyThis` produces:  
````markdown
# Publishing Files
## Publishing commands
```sh
dotnet build QuickPulse.Explains.WriteDocs
dotnet run --project QuickPulse.Explains.WriteDocs --no-build
```

### After publishing

- Open `docs/book.md` and review the generated changes.
````
### Missing files
These two pages point to inputs that are absent:  
```csharp
using QuickPulse.Explains;

[DocFile]
[DocCodeFile("Inputs/missing.sh", "sh")]
public class MissingCodeFile;

[DocFile]
[DocRawFile("Inputs/missing.md")]
public class MissingRawFile;
```
`Explain.OnlyThis<MissingCodeFile>` throws `DocCodeFileNotFoundException`, and `Explain.OnlyThis<MissingRawFile>` throws `DocRawFileNotFoundException`. Each message includes the path resolved from the declaring C# file. Use that path to check the input's filename and location.  
## Tables Reference
Chapter E used `DocTable` to build a linked index and to display measured response times. This reference focuses on data tables. Put `DocTable` on a class or method and name a static field or readable static property that returns an enumerable of rows. Use the overload with a source type when the member lives elsewhere, as the named tuple example does with Chapter E's tested `ResponseTimes.Samples`.  
```csharp
using QuickPulse.Explains;
using QuickPulse.Explains.Tests.BookExamples.ServiceReference.Topics;

[DocFile]
public class TableExamples
{
    [DocHeader("Record properties")]
    [DocTable(nameof(Readings))]
    public void ShowRecords() { }

    [DocHeader("Named tuples from chapter E")]
    [DocTable(typeof(ResponseTimes), nameof(ResponseTimes.Samples))]
    public void ShowNamedTuples() { }

    [DocHeader("Unnamed tuples")]
    [DocTable(nameof(UnnamedReadings))]
    public void ShowUnnamedTuples() { }

    [DocHeader("Arrays with explicit headers")]
    [DocTable(nameof(ArrayReadings), "Minute", "Elapsed (ms)", NullValue = "—")]
    public void ShowArrays() { }

    [DocHeader("Empty records")]
    [DocTable(nameof(NoReadings))]
    public void ShowEmptyRecords() { }

    [DocHeader("Empty arrays with explicit headers")]
    [DocTable(nameof(NoArrayReadings), "Minute", "Elapsed (ms)")]
    public void ShowEmptyArrays() { }

    private record Reading(int Minute, int? ElapsedMilliseconds);

    private static Reading[] Readings => [new(1, 80), new(2, null)];
    private static (int, int)[] UnnamedReadings => [(1, 80)];
    private static object?[][] ArrayReadings => [[1, 80], [2, null]];
    private static Reading[] NoReadings => [];
    private static object?[][] NoArrayReadings => [];
}
```
### Row shapes and headings
- Records, anonymous objects, and other objects with public readable instance properties use those properties as columns. Explains splits names such as `ElapsedMilliseconds` into words.
- Named value tuples use the names declared on the data member. Unnamed tuples and one-dimensional arrays use `Column 1`, `Column 2`, and so on.
- Explicit headers replace the inferred names in column order. Supply one non-empty, unique header per column. Numeric columns are right-aligned.  
### Null cells and empty sequences
A null cell displays `null` by default. Set `NullValue` to override it, as the array example does with an em dash. A null row is invalid.

An empty sequence can still produce headers when its declared element type supplies the schema, as an empty record sequence does. For empty array rows or an untyped sequence, supply explicit headers so Explains knows the table width.

Publishing `TableExamples` with `Explain.OnlyThis` produces:  
```markdown
# Table Examples
## Record properties

| Minute | Elapsed Milliseconds |
|---:|---:|
| 1 | 80 |
| 2 | null |

## Named tuples from chapter E

| Minute | Milliseconds |
|---:|---:|
| 1 | 80 |
| 2 | 52 |
| 3 | 64 |

## Unnamed tuples

| Column 1 | Column 2 |
|---:|---:|
| 1 | 80 |

## Arrays with explicit headers

| Minute | Elapsed (ms) |
|---:|---:|
| 1 | 80 |
| 2 | — |

## Empty records

| Minute | Elapsed Milliseconds |
|---:|---:|

## Empty arrays with explicit headers

| Minute | Elapsed (ms) |
|---|---|
```
### Invalid rows and headers
Rows must have the same runtime type and column count. Use a supported row shape for each item. For example, an `int[]` can be a row inside an enumerable, while an enumerable of individual integers supplies scalar rows and fails.

The following compiled fixtures fail when published. `InvalidOperationException` names the source member and, for invalid rows, gives the one-based row number. Header errors identify the missing schema or the expected column count.  
```csharp
using QuickPulse.Explains;

[DocFile]
[DocTable(nameof(Rows))]
public class NullRowTable
{
    internal static object?[][] Rows => [[1, 80], null!];
}

[DocFile]
[DocTable(nameof(Rows))]
public class MixedRowTable
{
    internal static object[] Rows => [(1, 80), new[] { 2, 52 }];
}

[DocFile]
[DocTable(nameof(Rows))]
public class RaggedRowTable
{
    internal static int[][] Rows => [[1, 80], [2]];
}

[DocFile]
[DocTable(nameof(Rows))]
public class ScalarRowTable
{
    internal static int[] Rows => [80];
}

[DocFile]
[DocTable(nameof(Rows))]
public class EmptyArrayTable
{
    internal static int[][] Rows => [];
}

[DocFile]
[DocTable(nameof(Rows), "Minute")]
public class WrongHeaderCountTable
{
    internal static (int Minute, int Milliseconds)[] Rows => [(1, 80)];
}
```
## Charts Reference
Chapter E charted a single set of response times. This example reuses those measurements as the **Before** series and adds an **After** series for comparison. Both charts use the same measurements, with numeric X values in the line chart and category labels in the bar chart.  
```csharp
using QuickPulse.Explains;
using QuickPulse.Explains.Tests.BookExamples.ServiceReference.Topics;

[DocFile]
public class ChartExamples
{
    [DocHeader("Line chart with a fixed range")]
    [DocLineChart(nameof(NumericSeries), "Response times before and after", "Minute", "Milliseconds",
        yAxisMinimum: 0, yAxisMaximum: 100)]
    public void ShowTrends() { }

    [DocHeader("Bar chart with automatic bounds")]
    [DocBarChart(nameof(CategoricalSeries), "Response times before and after", "Minute / series", "Milliseconds")]
    public void CompareMinutes() { }

    private static readonly (int Minute, int Milliseconds)[] After = [(1, 60), (2, 45), (3, 50)];

    private static ChartSeries[] NumericSeries =>
        [Numeric("Before", ResponseTimes.Samples), Numeric("After", After)];

    private static ChartSeries[] CategoricalSeries =>
        [Categorical("Before", ResponseTimes.Samples), Categorical("After", After)];

    private static ChartSeries Numeric(string name, IEnumerable<(int Minute, int Milliseconds)> samples) =>
        new(name, samples.Select(sample => ((double)sample.Minute, (double)sample.Milliseconds)));

    private static ChartSeries Categorical(string name, IEnumerable<(int Minute, int Milliseconds)> samples) =>
        new(name, samples.Select(sample => ($"Minute {sample.Minute}", (double)sample.Milliseconds)));
}
```
### Choose a data source and axis bounds
Apply `DocLineChart` or `DocBarChart` to a class or method and name a static field or readable static property. Use the overload that takes a source type when the member lives elsewhere. A sequence of `(x, y)` tuples makes a single series, as in Chapter E. For multiple series, return `ChartSeries` instances. The constructors accept either numeric X values or string labels, with numeric Y values.

Each series needs a unique, non-empty name and the same X values in the same order. Mermaid spaces the X values equally, so numeric labels identify points without changing the distance between them.

Pass `yAxisMinimum` and `yAxisMaximum` together to set the vertical scale. The line chart uses 0 to 100 milliseconds for both series. The bar chart omits the bounds so Mermaid chooses the range. Each category gets a slot per series, such as `Minute 1/1` and `Minute 1/2`. The key beneath the bar chart maps the numbered suffixes to the series names.

Publishing `ChartExamples` with `Explain.OnlyThis` produces the Mermaid below. Use a Mermaid-capable Markdown viewer to render the charts. Named line legends depend on the viewer's Mermaid version.  
````markdown
# Chart Examples
## Line chart with a fixed range
```mermaid
xychart-beta
    title "Response times before and after"
    x-axis "Minute" [1, 2, 3]
    y-axis "Milliseconds" 0 --> 100
    line "Before" [80, 52, 64]
    line "After" [60, 45, 50]
```
## Bar chart with automatic bounds
```mermaid
xychart-beta
    title "Response times before and after"
    x-axis "Minute / series" ["Minute 1/1", "Minute 1/2", "Minute 2/1", "Minute 2/2", "Minute 3/1", "Minute 3/2"]
    y-axis "Milliseconds"
    bar [80, 60, 52, 45, 64, 50]
```

**/1** Before · **/2** After
````
### Invalid chart data
Publishing throws `InvalidOperationException` when the data has mismatched X values, different series lengths, duplicate names, empty series, or non-finite numeric values. A source must also use one input shape consistently: either tuples or named series. The following compiled examples exercise those failures:  
```csharp
using QuickPulse.Explains;

internal static class InvalidChartData
{
    private static ChartSeries Before => new("Before", [("One", 80), ("Two", 52)]);

    internal static ChartSeries[] Reordered => [Before, new("After", [("Two", 45), ("One", 60)])];
    internal static ChartSeries[] Short => [Before, new("After", [("One", 60)])];
    internal static ChartSeries[] Duplicates => [Before, Before];
    internal static ChartSeries[] Empty => [new("After", Array.Empty<(double, double)>())];
    internal static (double, double)[] NonFinite => [(1, double.NaN)];
    internal static object[] Mixed => [(1, 80), Before];
}

[DocFile]
[DocLineChart(typeof(InvalidChartData), nameof(InvalidChartData.Reordered), "Times", "Minute", "Milliseconds")]
internal class ReorderedChart;

[DocFile]
[DocBarChart(typeof(InvalidChartData), nameof(InvalidChartData.Short), "Times", "Minute", "Milliseconds")]
internal class ShortChart;

[DocFile]
[DocLineChart(typeof(InvalidChartData), nameof(InvalidChartData.Duplicates), "Times", "Minute", "Milliseconds")]
internal class DuplicateNamesChart;

[DocFile]
[DocBarChart(typeof(InvalidChartData), nameof(InvalidChartData.Empty), "Times", "Minute", "Milliseconds")]
internal class EmptyChart;

[DocFile]
[DocLineChart(typeof(InvalidChartData), nameof(InvalidChartData.NonFinite), "Times", "Minute", "Milliseconds")]
internal class NonFiniteChart;

[DocFile]
[DocBarChart(typeof(InvalidChartData), nameof(InvalidChartData.Mixed), "Times", "Minute", "Milliseconds")]
internal class MixedChart;
```
## Custom Attributes Reference
Implement `IExplainsAttribute` to reuse a group of documentation fragments, code attributes, or both. `Expand()` returns the attributes to apply. These three bundles share the same interface:  
```csharp
using System.Runtime.CompilerServices;
using QuickPulse.Explains;

[AttributeUsage(AttributeTargets.Method)]
public sealed class UsageAttribute(string text) : Attribute, IExplainsAttribute
{
    public IEnumerable<Attribute> Expand() =>
    [
        new DocHeaderAttribute("Usage"),
        new DocContentAttribute(text)
    ];
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class RetrySnippetAttribute(
    [CallerFilePath] string file = "",
    [CallerLineNumber] int line = 0) : Attribute, IExplainsAttribute
{
    public IEnumerable<Attribute> Expand() =>
    [
        new CodeSnippetAttribute(file, line),
        new CodeReplaceAttribute("ForAttempt(3)", "ForAttempt(2)"),
        new CodeRemoveAttribute(" // Third retry test case")
    ];
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class DocumentedExampleAttribute(
    Type source,
    string member,
    [CallerFilePath] string file = "",
    [CallerLineNumber] int line = 0) : Attribute, IExplainsAttribute
{
    public IEnumerable<Attribute> Expand() =>
    [
        new DocHeaderAttribute("Combined bundle"),
        new DocExampleAttribute(source, member),
        new CodeExampleAttribute(file, line),
        new CodeRemoveAttribute(" // Test marker")
    ];
}
```
### Forward the file and line for extraction
When a bundle returns `CodeSnippetAttribute` or `CodeExampleAttribute`, capture **both** `CallerFilePath` and `CallerLineNumber` in the bundle constructor and pass both to the extraction marker, as `RetrySnippet` and `DocumentedExample` do above. They identify where the custom attribute was applied. If you leave them out when constructing the marker inside `Expand()`, its caller defaults point to the construction inside `Expand()`, in this case in `BundleAttributes.cs`, instead of the annotated source in `BundleExamples.cs`.  
### Apply the bundles and see the expansion order
```csharp
using QuickPulse.Explains;
using QuickPulse.Explains.Tests.Documentation.C_DocumentingATest;

[DocFile]
public class BundleExamples
{
    [DocContent("The retry policy takes a one-based attempt number.")]
    [Usage("Use the retry policy to calculate a delay.")]
    [DocContent("The next example shows the call.")]
    public void ShowUsage() { }

    [DocHeader("Code-only bundle")]
    [DocExample(typeof(RetrySamples), nameof(RetrySamples.Delay))]
    public void ShowDelay() { }

    [DocumentedExample(typeof(BundleExamples), nameof(RetryMessage))]
    public static string RetryMessage() => "Retry scheduled"; // Test marker
}

public static class RetrySamples
{
    [RetrySnippet]
    [CodeReplace("ForAttempt(2)", "ForAttempt(1)")]
    public static int Delay()
    {
        return RetryDelay.ForAttempt(3); // Third retry test case
    }
}
```
- **Documentation only.** `Usage` expands between the two direct `DocContent` attributes. Its heading appears before its paragraph because `Expand()` returns them in that order.
- **Code only.** `RetrySnippet` marks the method body, changes attempt 3 to 2, and removes the test comment. The direct `CodeReplace` after the bundle changes attempt 2 to 1. The compiled method still runs attempt 3.
- **Combined.** `DocumentedExample` adds a heading and a `DocExample` reference to the page. It also marks the annotated method as the source of that reference and removes the test comment from the extracted declaration.

The documentation and code passes can call `Expand()` separately. Return supported documentation fragments and code attributes directly. Apply page metadata such as `DocFile` on the class. Returning page metadata or another composite from `Expand()` raises an error.

Publishing `BundleExamples` with `Explain.OnlyThis` produces:  
````markdown
# Bundle Examples
The retry policy takes a one-based attempt number.  
## Usage
Use the retry policy to calculate a delay.  
The next example shows the call.  
## Code-only bundle
```csharp
return RetryDelay.ForAttempt(1);
```
## Combined bundle
```csharp
public static string RetryMessage() => "Retry scheduled";
```
````
## Troubleshoot Publishing
Start with the type, member, or path named in the error. The compiled examples below trigger four publishing failures through the public API:  
```csharp
using QuickPulse.Explains;

namespace QuickPulse.Explains.Tests.BookExamples.Failures
{
    [DocFile]
    [DocExample(typeof(ExampleSource), nameof(ExampleSource.Delay))]
    public class UnmarkedExample;

    [DocFile]
    [DocExample(typeof(ExampleSource), nameof(ExampleSource.Retry))]
    public class EmptyReplacement;

    public static class ExampleSource
    {
        public static int Delay() => 4;

        [CodeExample]
        [CodeReplace("", "retry")]
        public static string Retry() => "retry";
    }

    [DocFile]
    [DocInclude(typeof(SharedNotes))]
    public class CyclicPage;

    [DocInclude(typeof(CyclicPage))]
    public class SharedNotes;
}

namespace QuickPulse.Explains.Tests.BookExamples.Failures.Reserved
{
    [DocFile]
    public class ToC;
}
```
### The example exists, but Explains cannot find it
`Explain.OnlyThis<UnmarkedExample>` throws `CodeExampleNotFoundException`:  
```text
-------------------------
-- QuickPulse.Explains --
-------------------------
Code Example not found.
Looking for: 'QuickPulse.Explains.Tests.BookExamples.Failures.ExampleSource.Delay'.
-------------------------
```
Here, `Delay` is a real method. Add `CodeExample` to publish its declaration or `CodeSnippet` to publish its body. If the member is already marked, check the source type and the member name in `DocExample`.  
### A replacement search string is empty
`Explain.OnlyThis<EmptyReplacement>` throws `EmptyStringUsedInCodeReplaceAttributeException`:  
```text
-------------------------
-- QuickPulse.Explains --
-------------------------
Empty string used in CodeReplaceAttribute at 'QuickPulse.Explains.Tests.BookExamples.Failures.ExampleSource.Retry'.
-------------------------
```
Supply the literal text to search for as the first argument. An empty second argument removes a match, and `CodeRemove` expresses that directly.  
### Two sections include each other
`Explain.OnlyThis<CyclicPage>` throws `InvalidOperationException` and lists the cycle:  
```text
A documentation include cycle was found: QuickPulse.Explains.Tests.BookExamples.Failures.CyclicPage -> QuickPulse.Explains.Tests.BookExamples.Failures.SharedNotes -> QuickPulse.Explains.Tests.BookExamples.Failures.CyclicPage.
```
Break the cycle by removing one of the includes or by moving the shared text into a separate type that both pages can include.  
### A page conflicts with ToC.md
`Explain.These<ToC>` throws `InvalidOperationException` before writing any pages:  
```text
Output path 'ToC.md' is shared by the table of contents and QuickPulse.Explains.Tests.BookExamples.Failures.Reserved.ToC.
```
Rename the root-level page class to give it a unique output filename. `DocFileHeader` changes the visible heading while the class name supplies the filename.  
