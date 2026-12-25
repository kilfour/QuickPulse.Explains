using QuickPulse.Arteries;
using QuickPulse.Explains.Monastery;

namespace QuickPulse.Explains.Tests.Details;

public class DetailsTests
{
    [DocFile]
    [DocDetails("A & <B> \"C\"\nD")]
    private class Sections
    {
        [DocContent("First")]
        [DocHeader("Subheading", 1)]
        public void Start() { }

        [DocContent("Second")]
        [DocHeader("Next")]
        [DocDetails("More", Open = true)]
        [DocContent("Inside")]
        [DocDetails("Last", 1)]
        [DocContent("Last body")]
        [DocHeader("Higher")]
        [DocDetails("Optional")]
        [DocContent("Hidden")]
        [DocEndDetails]
        [DocContent("Outside")]
        public void Finish() { }
    }

    [Fact]
    public void Sections_span_methods_and_close_at_their_boundaries()
    {
        var output = Collect.ValuesOf<string>();
        TheScribe.GetArtery = _ => output;
        Explain.OnlyThis<Sections>("ignored.md");
        Assert.Equal(new[]
        {
            "# Sections", "", "<details>", "<summary>A &amp; &lt;B&gt; &quot;C&quot; D</summary>", "",
            "First  ", "### Subheading", "Second  ", "", "</details>", "", "## Next",
            "", "<details open>", "<summary>More</summary>", "", "Inside  ", "", "</details>", "",
            "", "<details>", "<summary>Last</summary>", "", "Last body  ", "", "</details>", "", "## Higher",
            "", "<details>", "<summary>Optional</summary>", "", "Hidden  ", "", "</details>", "", "Outside  "
        }, output.Values);
    }

    [Fact]
    public void Combined_book_closes_before_link_definitions_and_next_chapter()
    {
        var output = Collect.ValuesOf<string>();
        TheScribe.GetArtery = _ => output;
        Explain.This<Book.First>("ignored.md");
        var lines = output.Values.ToList();
        var close = lines.IndexOf("</details>");
        var body = lines[(lines.IndexOf("<details>") + 1)..close];
        Assert.Contains("Included  ", body);
        Assert.True(lines.FindIndex(s => s.StartsWith("[Second]:")) > close);
        Assert.True(lines.IndexOf("# Second") > close);
        Assert.Equal(2, lines.Count(s => s == "</details>"));
        Assert.Contains("public void Sample() { }", body);
        Assert.DoesNotContain(lines, s => s.Contains("[DocDetails") || s.Contains("[DocEndDetails"));
        Assert.Contains("| Time | Value |", body);
        Assert.Contains("    line [3, 5]", body);
        Assert.Contains("    bar [3, 5]", body);
        Assert.Contains("namespace QuickPulse.Explains.Tests.Details.Book;", body);
    }

    [Fact]
    public void Separate_pages_keep_navigation_outside_and_summaries_out_of_contents()
    {
        var first = Collect.ValuesOf<string>();
        var second = Collect.ValuesOf<string>();
        var contents = Collect.ValuesOf<string>();
        TheScribe.GetArtery = path => Path.GetFileName(path) switch
        {
            "First.md" => first,
            "Second.md" => second,
            _ => contents
        };
        Explain.These<Book.First>("ignored");
        Assert.Equal(new[] { "- [First](First.md)", "- [Second](Second.md)" }, contents.Values);
        foreach (var page in new[] { first, second })
        {
            var lines = page.Values.ToList();
            Assert.True(lines.FindIndex(s => s.Contains("ToC.md")) < lines.IndexOf("<details>"));
            Assert.Single(lines, s => s == "</details>");
            Assert.True(lines.FindLastIndex(s => s.Contains("ToC.md")) > lines.IndexOf("</details>"));
        }
    }

    [DocFile, DocDetails("  ")] private class Blank;
    [DocFile, DocDetails(null!)] private class Missing;
    [DocFile, DocEndDetails] private class Unmatched;

    [Fact]
    public void Invalid_sections_identify_the_owner_and_attribute()
    {
        Check<Blank>("DocDetails");
        Check<Missing>("DocDetails");
        Check<Unmatched>("DocEndDetails");

        static void Check<T>(string attribute)
        {
            var error = Assert.Throws<InvalidOperationException>(() => TheArchivist.ComposeOnly<T>());
            Assert.Contains(typeof(T).FullName!, error.Message);
            Assert.Contains(attribute, error.Message);
        }
    }
}
