# Quickstart

|◀|[△](../ToC.md "Contents")|[▶](../B_SharingContent/SharingContent.md "Sharing Content")|
|---|---|---|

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

|◀|[△](../ToC.md "Contents")|[▶](../B_SharingContent/SharingContent.md "Sharing Content")|
|---|---|---|

