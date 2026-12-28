### 1.0.0: unreleased
- **Breaking change** — Custom attribute bundles now implement `IExplainsAttribute` and return `IEnumerable<Attribute>` from `Expand()`. This replaces `IDocAttribute` and `ICodeAttribute` for documentation fragments, code attributes, and bundles that combine them.
- Expansion rejects unsupported results, including page metadata and nested composites. The error identifies the composite and the result it returned.

### 0.4.3
- Added `DocDetails` for collapsible sections that span methods. Sections close at the next heading of the same or higher level, another `DocDetails`, or the end of the chapter. Use `DocEndDetails` to close early or `Open = true` to start expanded.

### 0.4.2
- Extended `DocTable` to generate Markdown tables from static fields or properties on the current type or another type. It infers headers from property names and named tuples, right-aligns numeric columns and supports custom headers and `NullValue`.

### 0.4.1
- Extended `DocBarChart` to accept string X labels and named `ChartSeries`. Multiple series use adjacent numbered bars and a Markdown legend to avoid overlapping values in Mermaid.
- `Explain.These` now adds navigation below each page heading and at the bottom. Pass `navigation: false` to keep the previous output.
- Extended `DocLineChart` to support string X-axis labels and multiple named lines via `ChartSeries`. Mermaid 11.17.0 and later display a legend for named lines.

### 0.4.0
- Added `DocLineChart` for Mermaid line charts with the same data sources and optional Y-axis bounds as `DocBarChart`.
- **Breaking change** — Types in `QuickPulse.Explains.Monastery` and its subnamespaces are now internal. Use `Explain.This`, `Explain.OnlyThis`, or `Explain.These` to generate documentation.
- Completed XML documentation for the public API and made missing documentation a build error.
- Extended `CodeReplace`, `CodeRemove`, and `CodeFormat` to structs, constructors, properties, and fields.
- Fixed discovery of code examples and snippets on properties and constructors. Use `.ctor` for instance constructors and `.cctor` for static constructors in `DocExample`.
- Fixed links and table links in included content so they resolve relative to each published page.
- Updated `Explain.These` to report duplicate output paths and conflicts with `ToC.md` before writing any files.

### 0.3.20
- Added `IExplainsAttribute` for composing documentation and code attributes in one reusable attribute.

### 0.3.19
- Added composable documentation and code attributes through `IDocAttribute` and `ICodeAttribute`, with ordered expansion, caller-location-aware extraction, and reusable replacements and formatters.

### 0.3.18 
- Made Markdown code fences adapt to embedded backticks in literal code, code files, and extracted examples.
- Added `DocBarChart` support for rendering numeric tuple data as Mermaid XY bar charts.
- Fixed case-sensitive document links, section anchors, generic anchors, and namespace-prefix matching.
- Made includes recursive, detected include cycles, and preserved `NoHeader` per include occurrence.
- Limited code extraction to referenced examples, preserved blank lines and non-documentation attributes.
- Escaped Markdown table cells and Mermaid chart labels containing syntax-significant characters.

### 0.3.17
- Added a shared link contract for regular links and table links.
- Updated the renderer and writer integration for QuickPulse 0.4.0.

### 0.3.16
- Updated the rendering flows for the newer QuickPulse API.
- Updated the QuickPulse dependency to 0.3.7.

### 0.3.15
- Better Code Parsing: using Roslyn.
- DX improvements:
  - EmptyStringUsedInCodeReplaceAttributeException
  - DocCodeFileNotFoundException
  - DocRawFileNotFoundException
  - CodeExampleNotFoundException

### 0.3.14
- Allow for *partial* inclusion of external file.
- Optional boolean argument on `DocInclude` to omit the file header.

### 0.3.13
- Better DocLinks: navigation outside of docfile containing the link is now possible.
