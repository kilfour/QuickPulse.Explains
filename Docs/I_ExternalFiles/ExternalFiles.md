# External Files Reference

|[◀](../H_SourceTransformations/SourceTransformations.md "Source Extraction and Transformations Reference")|[△](../ToC.md "Contents")|[▶](../J_Tables/Tables.md "Tables Reference")|
|---|---|---|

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
## Select a line range
Here is the complete `Example/Inputs/publish.sh` input:  
```sh
#!/usr/bin/env sh
set -eu
dotnet build QuickPulse.Explains.WriteDocs
dotnet run --project QuickPulse.Explains.WriteDocs --no-build
echo "Documentation generated"
```
`skipLines: 2` skips the shebang and `set -eu`. `numberOfLines: 2` takes the next two lines and leaves the final `echo` out of the page. If you omit the count, Explains takes all remaining lines. The language argument sets the fence label and defaults to an unlabeled fence.  
## Insert Markdown directly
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
## Missing files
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

|[◀](../H_SourceTransformations/SourceTransformations.md "Source Extraction and Transformations Reference")|[△](../ToC.md "Contents")|[▶](../J_Tables/Tables.md "Tables Reference")|
|---|---|---|

