using QuickPulse.Explains.Abstractions;

namespace QuickPulse.Explains;

/// <summary>
/// Adds a Markdown table from a static enumerable member with optional column headings.
/// If no member matches, the name selects a child namespace of linked documents.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class DocTableAttribute(string namespaceName, params string[] columns) : DocFragmentAttribute
{
    /// <summary>Local member or child namespace.</summary>
    public string NamespaceName { get; } = namespaceName;
    /// <summary>Column headings in display order. Namespace tables link the first column to each document.</summary>
    public string[] Columns { get; } = columns;

    /// <summary>Reads rows from a static member of another type.</summary>
    public DocTableAttribute(Type dataSourceType, string dataMember, params string[] columns)
        : this(dataMember, columns) => DataSourceType = dataSourceType;

    /// <summary>Declaring type, defaulting to the documentation type.</summary>
    public Type? DataSourceType { get; }

    /// <summary>Name of the field or property supplying rows.</summary>
    public string DataMember => NamespaceName;

    /// <summary>Text displayed for missing values.</summary>
    public string NullValue { get; set; } = "null";
}
