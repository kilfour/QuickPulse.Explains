namespace QuickPulse.Explains.Tests.DocTests;


[DocFile]
[DocFileHeader("QuickPulse.Explains")]
[DocContent(
@"Generate Markdown from C# classes and test methods with `QuickPulse.Explains`.
Install the package in the project that contains your documentation.

```sh
dotnet add package QuickPulse.Explains
```

Import `QuickPulse.Explains` and mark each page with `[DocFile]`.
Choose how to publish the pages in the assembly containing `T`.

| Call | Output |
| --- | --- |
| `Explain.OnlyThis<T>(""page.md"")` | One page for `T` and its explicit includes. |
| `Explain.This<T>(""guide.md"")` | One file combining pages in the namespace of `T` and its descendants. |
| `Explain.These<T>(""docs"")` | One file per page in that scope, plus `ToC.md`. |

When publishing a folder, each page needs a unique output path. The root file `ToC.md` is reserved.

Each page has navigation below its heading and at the bottom. ◀ and ▶ follow the table of contents order, and △ returns to `ToC.md`. Hover over a link to see its destination title. The first and last pages leave the unavailable arrow unlinked.
To omit navigation while keeping the table of contents, use `Explain.These<T>(""docs"", navigation: false)`.

**Upgrading to 0.4.0** — The `Monastery` namespaces are now internal. Use the three `Explain` methods above to generate documentation.
")]
public class ReadMe;
