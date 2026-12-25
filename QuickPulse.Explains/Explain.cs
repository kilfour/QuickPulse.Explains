using QuickPulse.Explains.Monastery;
using QuickPulse.Instruments;

namespace QuickPulse.Explains;

/// <summary>
/// Generates documentation artifacts from annotated tests.
/// </summary>
public static class Explain
{
    /// <summary>
    /// Generates documentation starting at the specified type and scans its namespace and descendant namespaces
    /// for other [DocFile] classes to include, writing the combined output to a single file.
    /// </summary>
    /// <typeparam name="T">Type whose assembly and namespace define the documentation scope.</typeparam>
    /// <param name="filename">Destination Markdown file.</param>
    /// <exception cref="InvalidOperationException">An include cycle, ambiguous example or invalid chart was found.</exception>
    /// <exception cref="Exceptions.CodeExampleNotFoundException">A referenced example or snippet is missing.</exception>
    /// <exception cref="Exceptions.DocCodeFileNotFoundException">A referenced code file is missing.</exception>
    /// <exception cref="Exceptions.DocRawFileNotFoundException">A referenced Markdown file is missing.</exception>
    /// <exception cref="Exceptions.EmptyStringUsedInCodeReplaceAttributeException">A replacement has an empty search string.</exception>
    public static void This<T>(string filename)
    {
        var book = TheArchivist.Compose<T>();
        TheScribe.Print(filename, book);
    }

    /// <summary>
    /// Generates documentation only for the specified type, excluding related [DocFile] classes,
    /// and writes it to a single file.
    /// </summary>
    /// <typeparam name="T">Documentation type marked with <see cref="DocFileAttribute"/>.</typeparam>
    /// <param name="filename">Destination Markdown file.</param>
    /// <exception cref="InvalidOperationException">An include cycle, ambiguous example or invalid chart was found.</exception>
    /// <exception cref="Exceptions.CodeExampleNotFoundException">A referenced example or snippet is missing.</exception>
    /// <exception cref="Exceptions.DocCodeFileNotFoundException">A referenced code file is missing.</exception>
    /// <exception cref="Exceptions.DocRawFileNotFoundException">A referenced Markdown file is missing.</exception>
    /// <exception cref="Exceptions.EmptyStringUsedInCodeReplaceAttributeException">A replacement has an empty search string.</exception>
    public static void OnlyThis<T>(string filename)
    {
        var book = TheArchivist.ComposeOnly<T>();
        TheScribe.Print(filename, book);
    }

    /// <summary>
    /// Generates documentation starting at the specified type and scans its namespace and descendant namespaces
    /// for other [DocFile] classes to include, publishing each as a separate file within the target folder.
    /// By default, each page has navigation above and below its content in table of contents order.
    /// </summary>
    /// <typeparam name="T">Type whose assembly and namespace define the documentation scope.</typeparam>
    /// <param name="path">Output folder for the pages and <c>ToC.md</c>.</param>
    /// <exception cref="InvalidOperationException">An include cycle, ambiguous example or invalid chart was found. Output paths must also be unique and cannot conflict with <c>ToC.md</c>.</exception>
    /// <exception cref="Exceptions.CodeExampleNotFoundException">A referenced example or snippet is missing.</exception>
    /// <exception cref="Exceptions.DocCodeFileNotFoundException">A referenced code file is missing.</exception>
    /// <exception cref="Exceptions.DocRawFileNotFoundException">A referenced Markdown file is missing.</exception>
    /// <exception cref="Exceptions.EmptyStringUsedInCodeReplaceAttributeException">A replacement has an empty search string.</exception>
    public static void These<T>(string path) => These<T>(path, navigation: true);

    /// <inheritdoc cref="These{T}(string)"/>
    /// <param name="path">Output folder for the pages and <c>ToC.md</c>.</param>
    /// <param name="navigation">Show previous, contents and next links below each page heading and at the bottom.</param>
    public static void These<T>(string path, bool navigation)
    {
        if (string.IsNullOrWhiteSpace(path)) ComputerSays.No($"Path: '{path}' is not valid.");
        var book = TheArchivist.Compose<T>();
        TheScribe.Publish(path, book, navigation);
    }
}
