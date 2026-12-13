namespace ClassLibrary;

/// <summary>
/// Операции над строкой: число слов, их обратный порядок и число букв.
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

    /// <summary>Считает буквы. Цифры, пробелы и знаки не учитываются.</summary>
    public int CountLetters(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

        int count = 0;
        foreach (char symbol in text)
        {
            if (char.IsLetter(symbol))
                count++;
        }

        return count;
    }
}
