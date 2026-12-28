# Choose How to Publish

|[◀](../C_DocumentingATest/DocumentingATest.md "Turn a Test into a Documented Example")|[△](../ToC.md "Contents")|[▶](../E_ReferenceAndData/ReferenceAndData.md "Build a Reference Index and Chart Tested Data")|
|---|---|---|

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
## One page with OnlyThis
`OnlyThis<Handbook>` writes just the selected page and any sections it explicitly includes. This fixture has no includes, so `Handbook.md` contains only the handbook:  
```markdown
# Handbook
## Before you begin
```
## One book with This
`This<Handbook>` also discovers pages in the root namespace and its descendants. It writes one file, `Book.md`. The child namespace puts `Setup` one heading level below `Handbook`:  
```markdown
# Handbook
## Before you begin
## Setup
### Install the package
```
## A folder of linked pages with These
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

|[◀](../C_DocumentingATest/DocumentingATest.md "Turn a Test into a Documented Example")|[△](../ToC.md "Contents")|[▶](../E_ReferenceAndData/ReferenceAndData.md "Build a Reference Index and Chart Tested Data")|
|---|---|---|

