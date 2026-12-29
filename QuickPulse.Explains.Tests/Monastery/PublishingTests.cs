using QuickPulse.Arteries;
using QuickPulse.Explains.Monastery;

namespace QuickPulse.Explains.Tests.Publishing
{
    public class PublishingTests
    {
        [Fact]
        public void Property_and_constructor_markers_apply_their_replacements()
        {
            var output = Collect.ValuesOf<string>();
            TheScribe.GetArtery = _ => output;
            Explain.OnlyThis<Examples>("ignored.md");
            Assert.Contains("123", output.Values);
            Assert.Contains(output.Values, line => line.Contains("public Sample()") && !line.Contains("debug"));
        }

        [DocFile]
        [DocExample(typeof(Sample), nameof(Sample.Answer))]
        [DocExample(typeof(Sample), ".ctor")]
        private class Examples;

        private class Sample
        {
            [CodeSnippet, CodeReplace("42", "123")]
            public int Answer => 42;

            [CodeExample, CodeRemove("/*debug*/")]
            public Sample() { /*debug*/ }
        }

        [Fact]
        public void Nested_includes_resolve_links_and_tables_from_each_published_page()
        {
            var root = Collect.ValuesOf<string>();
            var other = Collect.ValuesOf<string>();
            TheScribe.GetArtery = path => Path.GetFileName(path) == "Root.md" ? root : other;
            Explain.These<Links.Root>("ignored");
            Assert.Contains("[Target]: Shared/Rows/Target.md#api-details", root.Values);
            Assert.Contains("| [Target](Shared/Rows/Target.md) |", root.Values);
            Assert.Contains("[Target]: ../Shared/Rows/Target.md#api-details", other.Values);
            Assert.Contains("| [Target](../Shared/Rows/Target.md) |", other.Values);
        }

        [Fact]
        public void Namespace_table_uses_the_first_column_value_as_the_link_text()
        {
            var output = Collect.ValuesOf<string>();
            TheScribe.GetArtery = path => Path.GetFileName(path) == "Index.md"
                ? output
                : Collect.ValuesOf<string>();

            Explain.These<LinkedTable.Index>("ignored", navigation: false);

            Assert.Contains("| [Custom label](Rows/Entry.md)| Entry description |", output.Values);
        }

        [Fact]
        public void Navigation_follows_contents_order_above_and_below_each_page()
        {
            var first = Collect.ValuesOf<string>();
            var middle = Collect.ValuesOf<string>();
            var last = Collect.ValuesOf<string>();
            var contents = Collect.ValuesOf<string>();
            TheScribe.GetArtery = path => Path.GetFileName(path) switch
            {
                "Root.md" => first,
                "Another.md" => middle,
                "Target.md" => last,
                _ => contents
            };
            Explain.These<Links.Root>("ignored");
            Assert.Equal(new[] { "- [Root](Root.md)", "  - [Another](Other/Another.md)",
                "    - [Target](Shared/Rows/Target.md)" }, contents.Values);
            Check(first.Values, "Root", """|◀|[△](ToC.md "Contents")|[▶](Other/Another.md "Another")|""");
            Check(middle.Values, "Another", """|[◀](../Root.md "Root")|[△](../ToC.md "Contents")|[▶](../Shared/Rows/Target.md "Target")|""");
            Check(last.Values, "Target", """|[◀](../../Other/Another.md "Another")|[△](../../ToC.md "Contents")|▶|""");

            static void Check(IEnumerable<string> output, string title, string row)
            {
                var lines = output.ToArray();
                Assert.Equal("# " + title, lines[0]);
                var table = "\n" + row + "\n|---|---|---|\n";
                Assert.Equal(table, lines[1]);
                Assert.Equal(table, lines[^1]);
                Assert.Equal(2, lines.Count(line => line.Contains("△")));
            }
        }

        [Fact]
        public void Navigation_can_be_disabled_without_losing_the_contents()
        {
            var output = Collect.ValuesOf<string>();
            TheScribe.GetArtery = _ => output;
            Explain.These<Links.Root>("ignored", navigation: false);
            Assert.DoesNotContain(output.Values, line => line.Contains("△"));
            Assert.Contains("- [Root](Root.md)", output.Values);
        }

        [Fact]
        public void Duplicate_pages_identify_both_types_before_opening_any_output()
        {
            var message = Collision<Duplicates.First.Intro>();
            Assert.Contains("Intro.md", message);
            Assert.Contains(typeof(Duplicates.First.Intro).FullName!, message);
            Assert.Contains(typeof(Duplicates.Second.Intro).FullName!, message);
        }

        [Fact]
        public void Table_of_contents_is_reserved_before_opening_any_output()
        {
            Assert.Contains("ToC.md", Collision<Reserved.ToC>());
        }

        private static string Collision<T>()
        {
            var opened = new List<string>();
            TheScribe.GetArtery = path =>
            {
                opened.Add(path);
                return Collect.ValuesOf<string>();
            };
            var error = Assert.Throws<InvalidOperationException>(() => Explain.These<T>("ignored"));
            Assert.Empty(opened);
            return error.Message;
        }
    }

    namespace Links
    {
        [DocFile, DocInclude(typeof(Middle))]
        internal class Root;
        [DocInclude(typeof(Shared.Content), true)]
        internal class Middle;
    }

    namespace Links.Other
    {
        [DocFile, DocInclude(typeof(Middle))]
        internal class Another;
    }

    namespace Links.Shared
    {
        [DocLink(typeof(Rows.Target), section: "API Details")]
        [DocTable("Rows", "Name")]
        internal class Content;
    }

    namespace Links.Shared.Rows
    {
        [DocFile]
        internal class Target;
    }

    namespace LinkedTable
    {
        [DocFile]
        internal class Index
        {
            [DocTable("Rows", "Name", "Description")]
            public void Entries() { }
        }
    }

    namespace LinkedTable.Rows
    {
        [DocFile]
        [DocColumn("Name", "Custom label")]
        [DocColumn("Description", "Entry description")]
        internal class Entry;
    }

    namespace Duplicates
    {
        internal class First { [DocFile] public class Intro; }
        internal class Second { [DocFile] public class Intro; }
    }

    namespace Reserved
    {
        [DocFile]
        internal class ToC;
    }
}
