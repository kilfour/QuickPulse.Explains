using QuickPulse.Explains.Tests.BookExamples.Deployment;

namespace QuickPulse.Explains.Tests.Documentation.G_IncludesAndLinks;

[DocFile]
[DocFileHeader("Includes and Links Reference")]
[DocContent("Two deployment guides reuse the same retry checklist. The checklist includes links to a third page, so each guide needs link definitions relative to its own location.")]
[DocCodeFile("DeploymentPages.cs", "csharp")]
[DocContent("Publish both guides and the settings page together. This example turns off page navigation so the output shows the links contributed by the shared content:")]
[DocExample(typeof(IncludesAndLinks), nameof(Publish))]
[DocHeader("Include shared content")]
[DocContent("""
`DocInclude(typeof(DeploymentNotes))` inserts the type's documentation and its title. The included type can omit `DocFile` when it serves only as shared content. Apply `DocInclude` to a class or a method, and repeat it to insert multiple sections.

Here, `DeploymentNotes` includes `RetryNotes`, which makes this a nested include. `noHeader: true` suppresses the title of that included type while keeping its body, including any explicit headings. Heading depth still reflects the include context. An include cycle fails during composition.

The root `DeploymentGuide.md` keeps the **Deployment Notes** title and the explicit **Retry checklist** heading:
""")]
[DocCodeFile("DeploymentGuide.expected.md", "markdown")]
[DocHeader("Link to a page or section")]
[DocContent("""
Put `DocLink` on a class and refer to its label with Markdown such as `[retry settings][Retries]`. When you omit the label, it defaults to the target type's name. Omit `section` to link to the page, or supply the heading text to link to a section. In this example, `Retry settings` becomes `#retry-settings`.

The shared link definitions resolve from each published page. In `Operations/OnCallGuide.md`, the links start with `../Reference/` because the guide is one directory deeper. This guide also uses `noHeader: true` on the outer include, so **Deployment Notes** is omitted here:
""")]
[DocCodeFile("OnCallGuide.expected.md", "markdown")]
[DocContent("Both guides link to `Reference/DeploymentSettings.md`. Its heading supplies the section named by the link:")]
[DocCodeFile("DeploymentSettings.expected.md", "markdown")]
public class IncludesAndLinks
{
    [Fact]
    public void Publishes_the_nested_includes_and_relative_links_shown_in_the_book()
    {
        var outputDirectory = Directory.CreateTempSubdirectory("explains-links-");
        try
        {
            Publish(outputDirectory.FullName);

            var actualFiles = Directory.GetFiles(outputDirectory.FullName, "*.md", SearchOption.AllDirectories)
                .Select(path => Path.GetRelativePath(outputDirectory.FullName, path).Replace('\\', '/'))
                .Order(StringComparer.Ordinal);
            Assert.Equal(
                ["DeploymentGuide.md", "Operations/OnCallGuide.md", "Reference/DeploymentSettings.md", "ToC.md"],
                actualFiles);

            PublishedExample.AssertMarkdownText(
                File.ReadAllText(Path.Combine(outputDirectory.FullName, "DeploymentGuide.md")),
                "DeploymentGuide.expected.md");
            PublishedExample.AssertMarkdownText(
                File.ReadAllText(Path.Combine(outputDirectory.FullName, "Operations", "OnCallGuide.md")),
                "OnCallGuide.expected.md");
            PublishedExample.AssertMarkdownText(
                File.ReadAllText(Path.Combine(outputDirectory.FullName, "Reference", "DeploymentSettings.md")),
                "DeploymentSettings.expected.md");
        }
        finally
        {
            outputDirectory.Delete(recursive: true);
        }
    }

    [CodeSnippet]
    private static void Publish(string outputDirectory)
    {
        Explain.These<DeploymentGuide>(outputDirectory, navigation: false);
    }
}
