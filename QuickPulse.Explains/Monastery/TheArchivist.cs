using QuickPulse;
using QuickPulse.Explains.Abstractions;
using QuickPulse.Explains.Monastery.CodeLocator;
using QuickPulse.Explains.Monastery.Fragments;
using QuickPulse.Explains.Formatters;
using QuickPulse.Explains.Monastery.Writings;
using QuickPulse.Explains.Monastery.Reading;
using QuickPulse.Explains.Monastery.Fragments.Tables;
using QuickPulse.Explains.Exceptions;
using System.Collections;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;


namespace QuickPulse.Explains.Monastery;

internal static class TheArchivist
{
    private static readonly AsyncLocal<Func<ICodeLocator>?> _override = new();

    public static Func<ICodeLocator> GetCodeLocator
    {
        get => _override.Value ?? (() => new FileSystemCodeLocator());
        set => _override.Value = value;
    }

    public static Book Compose<T>() => ComposeBook<T>(typeof(T).Assembly.GetTypes());
    public static Book ComposeOnly<T>() => ComposeBook<T>([typeof(T)]);

    private static Book ComposeBook<T>(Type[] types)
    {
        var root = typeof(T);
        var explanations = new Dictionary<Type, Explanation>();
        Explanation GetExplanation(Type type)
        {
            if (!explanations.TryGetValue(type, out var explanation))
            {
                explanation = ExplanationFromType(root, type);
                explanations.Add(type, explanation);
            }
            return explanation;
        }
        var pageTypes = TheReflectionist.GetDocFileTypes(types)
            .Where(type => IsNamespaceInScope(root.Namespace, type.Namespace))
            .ToReadOnlyCollection();
        var pages = pageTypes
            .Select(type => new Page(GetExplanation(type), TheCartographer.ChartPath(root, type)) { SourceType = type })
            .ToReadOnlyCollection();
        var inclusions = ResolveInclusions(pageTypes, GetExplanation);
        var examples = ResolveExamples(
            pages.Select(page => page.Explanation)
                .Concat(inclusions.Select(inclusion => inclusion.Explanation)));

        return new(pages, inclusions, examples);
    }

    private static bool IsNamespaceInScope(string? rootNamespace, string? currentNamespace)
    {
        rootNamespace ??= "";
        currentNamespace ??= "";
        return rootNamespace.Length == 0
            || currentNamespace == rootNamespace
            || currentNamespace.StartsWith(rootNamespace + ".", StringComparison.Ordinal);
    }

    private static IReadOnlyCollection<Inclusion> ResolveInclusions(
        IReadOnlyCollection<Type> pageTypes,
        Func<Type, Explanation> getExplanation)
    {
        var resolved = new Dictionary<Type, Inclusion>();
        var visiting = new List<Type>();

        foreach (var pageType in pageTypes)
            Visit(pageType);

        return [.. resolved.Values];

        void Visit(Type owner)
        {
            visiting.Add(owner);
            var includedTypes = getExplanation(owner).Fragments.OfType<InclusionFragment>()
                .Select(include => include.Included)
                .Distinct();

            foreach (var includedType in includedTypes)
            {
                var cycleStart = visiting.IndexOf(includedType);
                if (cycleStart >= 0)
                {
                    var cycle = visiting.Skip(cycleStart)
                        .Append(includedType)
                        .Select(type => type.FullName ?? type.Name);
                    throw new InvalidOperationException(
                        $"A documentation include cycle was found: {string.Join(" -> ", cycle)}.");
                }

                if (resolved.ContainsKey(includedType))
                    continue;

                resolved.Add(includedType, new Inclusion(includedType, getExplanation(includedType), false));
                Visit(includedType);
            }

            visiting.RemoveAt(visiting.Count - 1);
        }
    }

    private static IReadOnlyCollection<Example> ResolveExamples(
        IEnumerable<Explanation> explanations)
    {
        var references = explanations
            .SelectMany(explanation => explanation.Fragments)
            .OfType<CodeExampleFragment>()
            .Where(reference => reference.SourceType is not null)
            .DistinctBy(reference => (reference.Name, reference.SourceType))
            .ToList();
        var result = new List<Example>();
        var sources = new Dictionary<Type, List<(string Name, CodeAttribute[] Attributes)>>();

        foreach (var reference in references)
        {
            var sourceType = reference.SourceType!;
            if (!sources.TryGetValue(sourceType, out var codeSources))
            {
                var referencedNames = references.Where(candidate => candidate.SourceType == sourceType)
                    .Select(candidate => candidate.Name).ToHashSet(StringComparer.Ordinal);
                codeSources = TheReflectionist.GetCodeSources([sourceType], referencedNames);
                sources.Add(sourceType, codeSources);
            }
            var snippets = TheReflectionist.GetCodeMarkers<CodeSnippetAttribute>(codeSources)
                .Where(candidate => candidate.Item1 == reference.Name)
                .ToList();
            var examples = TheReflectionist.GetCodeMarkers<CodeExampleAttribute>(codeSources)
                .Where(candidate => candidate.Item1 == reference.Name)
                .ToList();

            if (snippets.Count + examples.Count > 1)
                throw new InvalidOperationException(
                    $"More than one code example matches '{reference.Name}'. " +
                    "Overloaded or multiply annotated members cannot be selected by name alone.");

            if (snippets.Count == 1)
                result.Add(ExampleFromDocSnippet(snippets[0]));
            else if (examples.Count == 1)
                result.Add(ExampleFromCodeExample(examples[0]));
        }

        return result;
    }

    private static Example ExampleFromDocSnippet((string Name, CodeSnippetAttribute Attribute, List<CodeReplaceAttribute> Replacements, List<CodeFormatAttribute> Formatters) docExample)
        => ExampleFrom(
                docExample.Name,
                docExample.Attribute.File,
                docExample.Attribute.Line,
                true,
                docExample.Replacements,
                docExample.Formatters,
                docExample.Attribute.CompositionAttributeNames);

    private static Example ExampleFromCodeExample(
        (string Name, CodeExampleAttribute Attribute, List<CodeReplaceAttribute> Replacements, List<CodeFormatAttribute> Formatters) docExample)
            => ExampleFrom(
                docExample.Name,
                docExample.Attribute.File,
                docExample.Attribute.Line,
                false,
                docExample.Replacements,
                docExample.Formatters,
                docExample.Attribute.CompositionAttributeNames);

    private static Example ExampleFrom(
        string name,
        string file,
        int line,
        bool asSnippet,
        List<CodeReplaceAttribute> replacements,
        List<CodeFormatAttribute> formatters,
        string[] compositionAttributeNames)
    {
        var source = string.Join(
            Environment.NewLine,
            GetCodeLocator().ReadAfter(file, 0));
        var newLines =
            CodeExampleExtractor
                .ExtractSource(source, file, line, asSnippet, compositionAttributeNames)
                .ReplaceLineEndings()
                .Split(Environment.NewLine)
                .Select(a => ApplyReplacements(name, a, replacements));
        var formattedLines = ApplyFormatters(newLines, formatters).ToList();
        var indentCorrected = Dedent(formattedLines, asSnippet);
        var result = string.Join(Environment.NewLine, indentCorrected);
        return new Example(name, result);
    }

    public static IEnumerable<string> Dedent(IEnumerable<string> lines, bool asSnippet)
    {
        var materialized = lines.ToList();
        var first = materialized.FindIndex(line => !string.IsNullOrWhiteSpace(line));
        if (first < 0)
            return [];

        var last = materialized.FindLastIndex(line => !string.IsNullOrWhiteSpace(line));
        var content = materialized.GetRange(first, last - first + 1);
        var indent = content
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Min(line => line.TakeWhile(char.IsWhiteSpace).Count());
        return content.Select(line => DedentLine(line, indent));
    }

    private static string DedentLine(string line, int indent)
        => line.Length >= indent ? line[indent..] : line;

    private static IEnumerable<string> ApplyFormatters(IEnumerable<string> code, List<CodeFormatAttribute> formatters)
    {
        var raw = code;
        foreach (var formatterAttr in formatters)
        {
            var formatter = (ICodeFormatter)Activator.CreateInstance(formatterAttr.FormatterType)!;
            raw = formatter.Format(raw);
        }
        return raw;
    }

    private static string ApplyReplacements(string name, string code, List<CodeReplaceAttribute> replacements)
    {
        var raw = code;
        foreach (var repl in replacements)
        {
            if (string.IsNullOrEmpty(repl.From)) throw new EmptyStringUsedInCodeReplaceAttributeException(name);
            raw = raw.Replace(repl.From, repl.To);
        }
        return raw;
    }

    private static Explanation ExplanationFromType(Type root, Type type)
    {
        var fragments = TheReflectionist.GetDocFragmentAttributes(type).ToList();
        var nonLinks = fragments.Where(a => a is not DocLinkAttribute);
        var links = fragments.Where(a => a is DocLinkAttribute);
        var body = CloseDetails(nonLinks.Select(a => ToFragment(a, root, type)), type);
        return new(GetHeaderText(type), [.. body, .. links.Select(a => ToFragment(a, root, type))]);
    }

    private static IEnumerable<Fragment> CloseDetails(IEnumerable<Fragment> fragments, Type owner)
    {
        DetailsFragment? current = null;
        foreach (var fragment in fragments)
        {
            if (current != null && (fragment is DetailsFragment ||
                fragment is HeaderFragment heading && heading.Level <= current.Level))
            {
                yield return new EndDetailsFragment();
                current = null;
            }

            if (fragment is DetailsFragment details)
            {
                if (string.IsNullOrWhiteSpace(details.Summary))
                    throw new InvalidOperationException($"DocDetails on '{owner.FullName}' requires a non-empty summary.");
                current = details;
            }
            else if (fragment is EndDetailsFragment)
            {
                if (current == null)
                    throw new InvalidOperationException($"DocEndDetails on '{owner.FullName}' has no open DocDetails section.");
                current = null;
            }
            yield return fragment;
        }
        if (current != null)
            yield return new EndDetailsFragment();
    }

    public static Fragment ToFragment(DocFragmentAttribute attr, Type root, Type type) => attr switch
    {
        DocHeaderAttribute a => new HeaderFragment(a.Header, a.Level),
        DocDetailsAttribute a => new DetailsFragment(a.Summary, a.Level, a.Open),
        DocEndDetailsAttribute => new EndDetailsFragment(),
        DocContentAttribute a => new ContentFragment(a.Content),
        DocCodeAttribute a => new CodeFragment(a.Code, a.Language),
        DocBarChartAttribute a => ChartFrom(type, a, "bar"),
        DocLineChartAttribute a => ChartFrom(type, a, "line"),
        DocIncludeAttribute a => new InclusionFragment(a.Included, a.NoHeader),
        DocExampleAttribute a => new CodeExampleFragment(a.Name, a.Language, a.SourceType),
        DocCodeFileAttribute a => new CodeFragment(TheCartographer.GetFileContents(a.Path, a.Filename, a.SkipLines, a.NumberOfLines), a.Language),
        DocRawFileAttribute a => new ContentFragment(TheCartographer.GetRawFileContents(a.Path, a.Filename)),
        DocLinkAttribute a => CreateLink(type, a),
        DocTableAttribute a => TableFrom(type, a),
        _ => throw new NotSupportedException(attr.GetType().Name)
    };

    private static MemberInfo? DataMember(Type type, string name)
    {
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        return type.GetField(name, flags) as MemberInfo ?? type.GetProperty(name, flags);
    }

    private static object? ReadData(MemberInfo member) => member switch
    {
        FieldInfo field => field.GetValue(null),
        PropertyInfo { CanRead: true } property => property.GetValue(null),
        _ => throw new InvalidOperationException($"Static data member '{member.Name}' must be readable.")
    };

    private static Fragment TableFrom(Type type, DocTableAttribute attribute)
    {
        var owner = attribute.DataSourceType ?? type;
        if (DataMember(owner, attribute.DataMember) is { } member)
            return TableData.Read(member, ReadData(member), attribute);

        if (attribute.DataSourceType == null && attribute.Columns.Length > 0)
        {
            var rows = GetColumns(type, attribute);
            if (rows.Length > 0)
                return new TableFragment(attribute.Columns, rows);
        }
        throw new InvalidOperationException(
            $"Static table data member '{attribute.DataMember}' was not found on '{owner.FullName}'.");
    }

    private static ChartFragment ChartFrom(Type type, IChart attribute, string plotType)
    {
        var dataSourceType = attribute.DataSourceType ?? type;
        var member = DataMember(dataSourceType, attribute.DataMember)
            ?? throw new InvalidOperationException(
                $"Static chart data member '{attribute.DataMember}' was not found on '{dataSourceType.FullName}'.");
        var data = ReadData(member);

        var source = $"Chart data member '{dataSourceType.FullName}.{attribute.DataMember}'";
        if (data is not IEnumerable items || data is string)
            throw new InvalidOperationException($"{source} must supply an enumerable of (x, y) tuples or ChartSeries.");

        var labels = new List<ChartLabel>();
        var plots = new List<ChartPlot>();
        var names = new HashSet<string>();
        var unnamed = new List<string>();
        foreach (var item in items)
        {
            if (item is ChartSeries series)
            {
                if (unnamed.Count != 0)
                    throw new InvalidOperationException($"{source} cannot mix tuples and ChartSeries.");
                if (string.IsNullOrWhiteSpace(series.Name) || !names.Add(series.Name))
                    throw new InvalidOperationException($"{source} requires unique non-empty series names. Got '{series.Name}'.");

                var context = $"{source}, series '{series.Name}'";
                var values = new List<string>();
                if (series.Points is null)
                    throw new InvalidOperationException($"{context} has null points.");
                foreach (var point in series.Points)
                    AddPoint(point, values, context);
                if (values.Count == 0)
                    throw new InvalidOperationException($"{context} has no points.");
                if (values.Count != labels.Count)
                    throw new InvalidOperationException($"{context} has {values.Count} points, expected {labels.Count}.");
                plots.Add(new(series.Name, values));
            }
            else
            {
                if (plots.Count != 0)
                    throw new InvalidOperationException($"{source} expected a ChartSeries at position {plots.Count + 1}.");
                AddPoint(item, unnamed, source);
            }
        }
        if (unnamed.Count > 0)
            plots.Add(new(null, unnamed));
        if (plots.Count == 0)
            throw new InvalidOperationException($"{source} has no points.");

        return new(plotType, attribute.Title, attribute.XAxis, attribute.YAxis, labels, plots,
            attribute.YAxisMinimum, attribute.YAxisMaximum);

        void AddPoint(object? point, List<string> values, string context)
        {
            var index = values.Count;
            context += $", point {index + 1}";
            if (point is not ITuple tuple || tuple.Length != 2)
                throw new InvalidOperationException($"{context} must be an (x, y) tuple.");

            var label = tuple[0] is string text
                ? new ChartLabel(text, true)
                : new ChartLabel(FormatChartValue(tuple[0], context + " X"), false);
            if (plots.Count == 0)
                labels.Add(label);
            else if (index >= labels.Count)
                throw new InvalidOperationException($"{context} exceeds the expected {labels.Count} points.");
            else if (labels[index] != label)
                throw new InvalidOperationException($"{context} expected X '{labels[index].Value}', got '{label.Value}'.");
            values.Add(FormatChartValue(tuple[1], context + " Y"));
        }
    }

    private static string FormatChartValue(object? value, string context)
    {
        if (value is byte or sbyte or short or ushort or int or uint or long or ulong or float or double or decimal)
        {
            var number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
            if (double.IsFinite(number))
                return number.ToString("G", CultureInfo.InvariantCulture);
        }
        throw new InvalidOperationException($"{context} must be a finite number.");
    }

    private static LinkFragment CreateLink(Type owner, DocLinkAttribute attribute)
    {
        var path = TheCartographer.ChartLinkPath(owner, attribute.Target);
        var local = GetLocalLinkLocation(attribute);
        var anchor = string.IsNullOrWhiteSpace(attribute.Section) ? "" : local;
        return new(attribute.Name, path + anchor, local) { Target = attribute.Target, Anchor = anchor };
    }

    private static string GetLocalLinkLocation(DocLinkAttribute attribute)
        => "#" + FormatLink(
            string.IsNullOrWhiteSpace(attribute.Section)
                ? GetHeaderText(attribute.Target)
                : attribute.Section);

    private static string GetLocalLinkLocation(Type type)
        => "#" + FormatLink(GetHeaderText(type));

    private static string FormatLink(string input)
    {
        var decoded = WebUtility.HtmlDecode(input);
        var result = new StringBuilder(decoded.Length);
        var previousWasWhitespace = false;

        foreach (var character in decoded)
        {
            if (char.IsWhiteSpace(character))
            {
                if (!previousWasWhitespace)
                    result.Append('-');
                previousWasWhitespace = true;
                continue;
            }

            previousWasWhitespace = false;
            if (char.IsLetterOrDigit(character) || character is '-' or '_')
                result.Append(char.ToLowerInvariant(character));
        }

        return result.ToString();
    }

    // IEnumerables ?
    private static RowFragment[] GetColumns(Type type, DocTableAttribute attribute)
    {
        var typesWithColumns = TheReflectionist.GetColumns(type, attribute);
        var result = new List<RowFragment>();
        foreach (var (rowType, columns) in typesWithColumns)
        {
            FirstCellFragment firstCell = null!;
            var cells = new List<CellFragment>();
            var first = true;
            foreach (var col in attribute.Columns)
            {
                var column = columns.SingleOrDefault(a => a.ColumnName == col);
                var content = column == null ? " " : column.Content;
                if (first)
                {
                    first = false;
                    if (string.IsNullOrWhiteSpace(content))
                        content = GetHeaderText(rowType);
                    var path = TheCartographer.ChartLinkPath(type, rowType);
                    firstCell = new(content, path, GetLocalLinkLocation(rowType)) { Target = rowType };
                    continue;
                }
                cells.Add(new(content));
            }
            result.Add(new RowFragment(firstCell, [.. cells]));
        }
        return [.. result];
    }

    private static string GetHeaderText(Type type)
    {
        var docFileHeader = TheReflectionist.GetDocFileHeader(type);
        if (!string.IsNullOrEmpty(docFileHeader)) return docFileHeader;
        var result = type.Name;
        result = result.EndsWith("Tests") ? result.Substring(0, result.Length - 5) : result;
        result = result.EndsWith("Test") ? result.Substring(0, result.Length - 4) : result;
        if (result.Contains('_'))
            result = string.Join("", result.Split("_").Skip(1));
        result = result.Replace("_", " ");
        return result.Aggregate("", (a, b) => char.IsUpper(b) ? a + " " + b : a + b).Trim();
    }

    public static IReadOnlyCollection<T> ToReadOnlyCollection<T>(this IEnumerable<T> source)
        => source as IReadOnlyCollection<T> ?? [.. source];
}
