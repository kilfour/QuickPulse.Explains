# Page Structure Reference

|[◀](../E_ReferenceAndData/ReferenceAndData.md "Build a Reference Index and Chart Tested Data")|[△](../ToC.md "Contents")|[▶](../G_IncludesAndLinks/IncludesAndLinks.md "Includes and Links Reference")|
|---|---|---|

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
## Page markers and titles
`[DocFile]` marks a class for publishing. Put it once on the class.

`[DocFileHeader("Choose an output path")]` sets the page title. It also goes once on the class. Supply the title text and the renderer adds the heading markers. With no override, Explains derives the title from the class name and removes a trailing `Test` or `Tests`.

Publishing `PublishOutputTests` with `Explain.OnlyThis` produces:  
```markdown
# Publish Output
```
## Headings, prose, and code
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

|[◀](../E_ReferenceAndData/ReferenceAndData.md "Build a Reference Index and Chart Tested Data")|[△](../ToC.md "Contents")|[▶](../G_IncludesAndLinks/IncludesAndLinks.md "Includes and Links Reference")|
|---|---|---|

