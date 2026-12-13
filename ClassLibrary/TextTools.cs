namespace ClassLibrary;

/// <summary>
/// Операции над строкой.
/// </summary>
public class TextTools
{
    private static readonly char[] Separators = [' ', '\t', '\r', '\n'];

    /// <summary>Считает слова. Слова разделены пробелами и переводами строк.</summary>
    public int CountWords(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(Separators, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
