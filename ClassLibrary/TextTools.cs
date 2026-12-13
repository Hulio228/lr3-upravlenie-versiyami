namespace ClassLibrary;

/// <summary>
/// Операции над строкой: число слов и их обратный порядок.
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

    /// <summary>Слова в обратном порядке, разделённые одним пробелом.</summary>
    public string ReverseWords(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "";

        string[] words = text.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
        Array.Reverse(words);
        return string.Join(" ", words);
    }
}
