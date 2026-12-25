# QuickPulse.Explains
Generate Markdown from C# classes and test methods with `QuickPulse.Explains`.
Install the package in the project that contains your documentation.

```sh
dotnet add package QuickPulse.Explains
```

Import `QuickPulse.Explains` and mark each page with `[DocFile]`.
Choose how to publish the pages in the assembly containing `T`.

| Call | Output |
| --- | --- |
| `Explain.OnlyThis<T>("page.md")` | One page for `T` and its explicit includes. |
| `Explain.This<T>("guide.md")` | One file combining pages in the namespace of `T` and its descendants. |
| `Explain.These<T>("docs")` | One file per page in that scope, plus `ToC.md`. |

When publishing a folder, each page needs a unique output path. The root file `ToC.md` is reserved.

Each page has navigation below its heading and at the bottom. ◀ and ▶ follow the table of contents order, and △ returns to `ToC.md`. Hover over a link to see its destination title. The first and last pages leave the unavailable arrow unlinked.
To omit navigation while keeping the table of contents, use `Explain.These<T>("docs", navigation: false)`.

**Upgrading to 0.4.0** — The `Monastery` namespaces are now internal. Use the three `Explain` methods above to generate documentation.
  
## A Simple File
This example shows how to add documentation for a simple file.  
### Adding a `DocFile` Attribute
Mark a class with `[DocFile]` and call `Explain.OnlyThis` to write its Markdown.

```csharp
using QuickPulse.Explains;

Explain.OnlyThis<ASimpleFile>("HowTo.md");

[DocFile]
public class ASimpleFile { }
```

The default heading comes from the class name.
```markdown
# A Simple File
```  
### The `DocFileHeader` Attribute
It is also possible to supply a *custom* header by applying a `DocFileHeader` attribute to the class definition.
```csharp
[DocFile]
[DocFileHeader("My Custom Header")]
public class ASimpleFile { }
```
```markdown
# My Custom Header
```
**Note:** Both `DocFile` and `DocFileHeader` are restricted to class definitions.
  
### Paragraphs with `DocContent`
In order to add some text, rendered as is to the output use the `DocContent` attribute.
```csharp
[DocFile]
[DocContent("This example shows how to add documentation for a simple file.")]
public class ASimpleFile { }

```
Renders as:
```markdown
# A Simple File
This example shows how to add documentation for a simple file.
```
> Do you see where this is going ?
  
`DocContent` is also a valid attribute on methods.
```csharp
[DocFile]
[DocContent("This example shows how to add documentation for a simple file.")]
public class ASimpleFile 
{ 
    [Fact]
    [DocContent("By putting this attribute on the class, ...")] 
    public void DocFile_Attribute_Test()
    {
        // test code here
    }
}
```
Renders as:
```markdown
# A Simple File
This example shows how to add documentation for a simple file.
By putting this attribute on the class, ...
```
  
### `DocHeader`
`DocHeader` is only valid on methods. It renders the way you would think, as a header, one level higher than the DocFileHeader.
So:
```csharp
[DocFile]
[DocContent("This example shows how to add documentation for a simple file.")]
public class ASimpleFile 
{ 
    [Fact]
    [DocHeader("Adding a `DocFile` Attribute")]
    [DocContent("By putting this attribute on the class, ...")] 
    public void DocFile_Attribute_Test()
    {
        // test code here
    }
}
```
Renders as:
```markdown
# A Simple File
This example shows how to add documentation for a simple file.
## Adding a `DocFile` Attribute
By putting this attribute on the class, ...
```
  
If, occasionally, you need to have a header of a different level, for a small sub section or so,
there is an overload of `DocHeader` which takes an `int` parameter. 
This parameter gets added to the context aware current level of the header.

So, this:
```csharp
[DocFile]
public class ASimpleFile 
{ 
    [Fact]
    [DocHeader("Level Two")]
    [DocHeader("Level Three", 1)] 
    public void MyMethod() { }
}
```
Renders as:
```markdown
# A Simple File
## Level Two
### Level Three
```
  
When you combine pages with `Explain.This`, namespace depth sets the heading level.
With `Explain.These`, each page starts with its own top-level heading.
  
### Sharing content with `DocInclude`
Use `DocInclude` to insert another type’s documentation. The included type can omit `[DocFile]`.
Set `noHeader: true` to omit its heading. Includes can nest, but a cycle stops generation.

```csharp
[DocFile]
public class ASimpleFile 
{  
    [DocHeader("Header From My Method")]
    [DocInclude(typeof(SomeOtherClass))] 
    public void MyMethod() { }
}

public class SomeOtherClass 
{ 
    [DocHeader("Header From SomeOtherClass Method")] 
    public void MyOtherMethod() { }
}
```
It renders as:
```markdown
# A Simple File
## Header From My Method
## Some Other Class
### Header From SomeOtherClass Method
```
Links and table links in shared content resolve relative to the page that includes it.
  
## The Living Doc
Mark the source with `CodeExample` or `CodeSnippet`, then use `DocExample` where the code should appear.
Keep the original C# files available when generating documentation. The generator reads them using the file path and line recorded at compile time.

```csharp
[DocFile]
[DocExample(typeof(Settings), nameof(Settings.RetryLimit))]
public class Guide { }
```
  
```csharp
public class Settings
{
    [CodeExample]
    [CodeReplace("3", "5")]
    public int RetryLimit => 3;
}
```
The generated example shows the replacement. The value in the running program stays the same.  
```csharp
public int RetryLimit => 5;
```
### Choosing what to extract
`CodeExample` includes the full declaration of a class, struct, method, constructor, property or field.  
`CodeSnippet` extracts a method or constructor body, a property expression, initializer or getter body, or a field initializer.

Use `[DocExample(typeof(Settings))]` for a marked type. For a member, supply its name as the second argument.
Use `".ctor"` for an instance constructor and `".cctor"` for a static constructor. Mark only one overload per name.

### Transforming extracted code

The generator removes documentation attributes, then applies `CodeReplace` and `CodeRemove` in order.
Both match literal text within each line. For custom formatting, implement `ICodeFormatter` from
`QuickPulse.Explains.Formatters` and apply `[CodeFormat(typeof(MyFormatter))]`.
The formatter needs a public parameterless constructor. Formatters run before the generator removes common indentation.

### Including external files

`[DocCodeFile("Example.cs", "csharp", skipLines: 2, numberOfLines: 5)]` skips two lines and displays the next five in a code block.
Omit `numberOfLines` to include all remaining lines. Use `[DocRawFile("notes.md")]` to insert Markdown directly.
Relative paths start in the directory containing the source file where you applied the attribute.
  
### Tables from executable data
Use `[DocTable(nameof(Results))]` on a class or method to display rows from a static field or property.
The first table calculates Fahrenheit and the freezing flag for each available reading. The second keeps the missing reading, labels the units and displays a dash for null.
  
```csharp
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
```

| Index | UTC | Celsius | Fahrenheit | Below Freezing |
|---:|---|---:|---:|---|
| 0 | 10:00 | -5 | 23 | true |
| 1 | 10:15 | 0 | 32 | false |
| 2 | 10:30 | 10 | 50 | false |


| Time (UTC) | °C |
|---|---:|
| 10:00 | -5 |
| 10:15 | 0 |
| 10:30 | 10 |
| 10:45 | — |

Public readable properties supply the columns of anonymous objects, records and classes. Named tuples keep their names when the field or property declares them. Unnamed tuples and arrays use `Column 1`, `Column 2` and so on.
Pass one heading per column to override the defaults. For another type, use `[DocTable(typeof(Temperatures), nameof(Temperatures.Readings))]`.
Rows must have the same type and width. For an empty sequence of arrays or objects without a declared schema, supply headings.  
### Line and bar charts
Use `DocLineChart` to show a trend or `DocBarChart` to compare values.
Both read (x, y) pairs with numeric or string X labels from a static field or property. Mermaid displays the labels in the order supplied.
Omit the last two arguments to scale the vertical axis automatically.

The table and line chart below both read the same response time samples. Include this example with `[DocInclude(typeof(ResponseTimes), noHeader: true)]`.
  
```csharp
[DocTable(nameof(Samples))]
[DocLineChart(nameof(Samples), "Response time", "Minute", "Milliseconds", 0, 100)]
public class ResponseTimes
{
    private static (int Minute, int Milliseconds)[] Samples =>
        [(1, 80), (2, 52), (3, 64), (4, 38), (5, 25)];
}
```

| Minute | Milliseconds |
|---:|---:|
| 1 | 80 |
| 2 | 52 |
| 3 | 64 |
| 4 | 38 |
| 5 | 25 |

```mermaid
xychart-beta
    title "Response time"
    x-axis "Minute" [1, 2, 3, 4, 5]
    y-axis "Milliseconds" 0 --> 100
    line [80, 52, 64, 38, 25]
```
To compare lines or bars, return a sequence of `ChartSeries` with distinct names.
Each series takes `(string, double)` or `(double, double)` points with the same X values in the same order.
Mermaid spaces labels equally, even for irregular times. All series share one Y scale.
Use `typeof(Source)` before the member name to read from another type.

Named lines use the native legend in Mermaid 11.17.0 or later. Older viewers may omit the legend.
Where values coincide, the last line drawn covers earlier lines.
  
```csharp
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
```
```mermaid
xychart-beta
    title "Power output"
    x-axis "UTC" ["10:00", "10:15", "10:30"]
    y-axis "kW"
    line [300, 600, 450]
```
```mermaid
xychart-beta
    title "Actual injection limit"
    x-axis "UTC" ["10:00", "10:15", "10:30"]
    y-axis "Flow (g/s)"
    line "Flow limit" [100, 110, 120]
    line "Gateway" [100, 110, 0]
    line "Direct sampling" [100, 0, 0]
```

The first bar chart shows which meter readings are available. The second compares three ways to calculate energy for each 15-minute interval. LeftHours needs the starting reading, RightHours needs the ending reading, and TrapezoidalHours needs both. Only the interval starting at 10:30 has both readings.

Mermaid overlays separate bar plots. To keep equal values visible, `DocBarChart` puts multiple series side by side in one colour. Each label ends with the series number from the legend below the chart. For example, `10:30/2` means RightHours at 10:30. Keep labels short because each series needs its own slot.
  
```csharp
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
```
```mermaid
xychart-beta
    title "Reading availability"
    x-axis "UTC" ["10:00", "10:15", "10:30", "10:45"]
    y-axis "Available" 0 --> 1
    bar [1, 0, 1, 1]
```
```mermaid
xychart-beta
    title "Interval availability"
    x-axis "UTC" ["10:00/1", "10:00/2", "10:00/3", "10:15/1", "10:15/2", "10:15/3", "10:30/1", "10:30/2", "10:30/3"]
    y-axis "Available" 0 --> 1
    bar [1, 0, 0, 0, 1, 0, 1, 1, 1]
```

**/1** LeftHours · **/2** RightHours · **/3** TrapezoidalHours

### Collapsible sections
Put `[DocDetails("Validation")]` before the first example. The section continues across methods until another `DocDetails`, a heading at the same or higher level, or the end of the chapter. Included types close their own sections.
Use the same level offset as `DocHeader`. For example, `[DocDetails("Validation", level: 1)]` keeps headings at level 2 inside. A new details section always replaces the previous one.

The next two tests share one summary. Expand it to see both checks.  

<details>
<summary>Validation</summary>

A negative retry count is invalid.  
```csharp
[Fact]
public void NegativeRetries()
{
    Assert.Throws<ArgumentOutOfRangeException>(() => Delay(-1));
}
```
Zero retries require no delay.  
```csharp
[Fact]
public void NoRetries()
{
    Assert.Equal(TimeSpan.Zero, Delay(0));
}
```

</details>


<details open>
<summary>Implementation details</summary>

```csharp
private static TimeSpan Delay(int retries)
{
    ArgumentOutOfRangeException.ThrowIfNegative(retries);
    return TimeSpan.FromSeconds(retries * 2);
}
```

</details>

The implementation starts expanded with `[DocDetails("Implementation details", Open = true)]`. An explicit `[DocEndDetails]` puts this paragraph outside it without a new heading.

The next section includes a table and a Mermaid chart. Use a Markdown viewer that supports HTML details and pipe tables. Viewers without Mermaid support show the chart source. Some viewers may have trouble sizing diagrams while hidden.  

<details>
<summary>Response time samples and chart</summary>


| Minute | Milliseconds |
|---:|---:|
| 1 | 80 |
| 2 | 52 |
| 3 | 64 |
| 4 | 38 |
| 5 | 25 |

```mermaid
xychart-beta
    title "Response time"
    x-axis "Minute" [1, 2, 3, 4, 5]
    y-axis "Milliseconds" 0 --> 100
    line [80, 52, 64, 38, 25]
```

</details>

## Talking About The Tools
As I use aforementioned method off documenting stuff in all of my test projects, I will most likely end up putting
all of the various tools which are duplicated across multiple projects right now inside of this little box over here.  
### LinesReader: Sequential Line Navigation
`LinesReader` is a lightweight utility intended for use in tests. It provides simple,
sequential line-by-line reading over string content.

**Creating a Reader**

**- From text input (newline-separated):**
```csharp
var reader = LinesReader.FromText(aString);
```

**- From a list of strings:**
```csharp
var reader = LinesReader.FromStringList(new[] { "line1", "line2" });
```

**Basic usage:**
```csharp
var reader = LinesReader.FromText(someText);
Assert.Equal("This is the first line of a two line text.", reader.NextLine());
reader.Skip();
Assert.True(reader.EndOfContent());
```

**Error Handling:**

LinesReader throws exceptions if:
- You call `NextLine()`, `NextLines()` or `Skip()` past the end of the content.
- You use the reader before it's initialized.
- You call `EndOfContent()` when there are still lines to read.

#### SkipToLineContaining
Utility function that allows you to skip ahead to the first line containing a specific string.

#### ReadLines(int howMany)
Returns an array of strings, starting at current index and reading `howMany` lines into said array.


#### AsAssertsToLogFile
`.AsAssertsToLogFile()` outputs the contents of the reader as xUnit `Assert.Equal(...)` statements,
writing them to a log file using QuickPulse's default location:
> `.quickpulse\quick-pulse-{unique}.log`.
**Example:**
```csharp
LinesReader.FromStringList(["one", "two"]).AsAssertsToLogFile();
```
*Produces output like:*
```csharp
        Assert.Equal("one", reader.NextLine());
        Assert.Equal("two", reader.NextLine());
        Assert.True(reader.EndOfContent());
```  
