using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using QuickPulse.Explains.Monastery.Fragments;

namespace QuickPulse.Explains.Monastery;

internal record DataTableFragment(string[] Headers, bool[] Numeric, List<string[]> Rows) : Fragment;

internal static class TableData
{
    private record Column(string Name, Type Type);
    private record Schema(Column[] Columns, Func<object, object?[]> Values);

    public static DataTableFragment Read(MemberInfo member, object? data, DocTableAttribute attribute)
    {
        var source = $"Table data member '{member.DeclaringType}.{member.Name}'";
        if (data is not IEnumerable items || data is string)
            throw new InvalidOperationException($"{source} must supply an enumerable of rows.");

        var declared = member is FieldInfo field ? field.FieldType : ((PropertyInfo)member).PropertyType;
        var element = declared.GetInterfaces().Prepend(declared)
            .FirstOrDefault(t => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            ?.GetGenericArguments()[0];
        var names = member.GetCustomAttribute<TupleElementNamesAttribute>()?.TransformNames;
        var headers = attribute.Columns;
        var rows = new List<string[]>();
        Type? shape = null;
        Schema? schema = null;
        bool?[] numeric = [];
        foreach (var row in items)
        {
            var context = $"{source} row {rows.Count + 1}";
            if (row == null)
                throw new InvalidOperationException($"{context} is null.");
            shape ??= row.GetType();
            if (shape != row.GetType())
                throw new InvalidOperationException($"{context} has inconsistent shape. Expected {shape}, got {row.GetType()}.");
            if (schema == null)
            {
                schema = Describe(shape, (row as Array)?.Length, element == shape ? names : null, context);
                InitializeColumns(schema.Columns);
            }
            var values = schema.Values(row);
            if (values.Length != numeric.Length)
                throw new InvalidOperationException($"{context} has {values.Length} columns, expected {numeric.Length}.");
            var cells = new string[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                var value = values[i];
                if (value != null)
                    numeric[i] = numeric[i] != false && IsNumeric(value.GetType());
                cells[i] = value switch
                {
                    null => attribute.NullValue,
                    bool b => b ? "true" : "false",
                    _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""
                };
            }
            rows.Add(cells);
        }

        if (schema == null)
        {
            if (element == null || element == typeof(object))
                element = typeof(object[]);
            if (element.IsArray && headers.Length == 0)
                throw new InvalidOperationException($"{source} is empty. Supply explicit headers to determine columns.");
            schema = Describe(element, headers.Length, names, source);
            InitializeColumns(schema.Columns);
        }
        var alignment = schema.Columns.Select((c, i) => numeric[i] ?? IsNumeric(c.Type)).ToArray();
        return new(headers, alignment, rows);

        void InitializeColumns(Column[] columns)
        {
            if (headers.Length == 0)
                headers = columns.Select(c => c.Name).ToArray();
            if (headers.Length != columns.Length)
                throw new InvalidOperationException($"{source} expected {columns.Length} headers, received {headers.Length}.");
            if (headers.Any(string.IsNullOrWhiteSpace) || headers.Distinct().Count() != headers.Length)
                throw new InvalidOperationException($"{source} requires non-empty, unique column headers.");
            numeric = new bool?[columns.Length];
        }
    }

    private static Schema Describe(Type type, int? width, IList<string?>? names, string context)
    {
        if (type.IsArray && type.GetArrayRank() == 1 && width > 0)
            return new(Enumerable.Range(1, width.Value)
                .Select(i => new Column($"Column {i}", type.GetElementType()!)).ToArray(),
                row => ((Array)row).Cast<object?>().ToArray());

        if (type.IsValueType && typeof(ITuple).IsAssignableFrom(type) && type.IsGenericType
            && type.GetGenericTypeDefinition().FullName!.StartsWith("System.ValueTuple`", StringComparison.Ordinal))
        {
            var types = TupleTypes(type).ToArray();
            return new(types.Select((t, i) => new Column(names?.ElementAtOrDefault(i) is string name
                ? Heading(name) : $"Column {i + 1}", t)).ToArray(),
                row => Enumerable.Range(0, types.Length).Select(i => ((ITuple)row)[i]).ToArray());
        }

        if (!typeof(IEnumerable).IsAssignableFrom(type) && !IsNumeric(type))
        {
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetMethod?.IsPublic == true && p.GetIndexParameters().Length == 0).ToArray();
            if (properties.Any(p => p.PropertyType.IsByRefLike || p.PropertyType.IsPointer))
                throw new InvalidOperationException($"{context} has unsupported column types.");
            if (properties.Length > 0)
                return new(properties.Select(p => new Column(Heading(p.Name), p.PropertyType)).ToArray(),
                    row => properties.Select(p => p.GetValue(row)).ToArray());
        }
        throw new InvalidOperationException($"{context} has unsupported row type {type}. Expected readable properties, a value tuple or a non-empty one-dimensional array.");
    }

    private static IEnumerable<Type> TupleTypes(Type type)
    {
        var args = type.GetGenericArguments();
        return args.Length == 8 ? args.Take(7).Concat(TupleTypes(args[7])) : args;
    }

    private static string Heading(string name) =>
        Regex.Replace(name, @"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", " ");

    private static bool IsNumeric(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return !type.IsEnum && (Type.GetTypeCode(type) is >= TypeCode.SByte and <= TypeCode.Decimal
            || type == typeof(Half) || type == typeof(Int128) || type == typeof(UInt128)
            || type == typeof(nint) || type == typeof(nuint) || type == typeof(System.Numerics.BigInteger));
    }
}
