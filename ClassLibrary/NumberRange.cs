namespace ClassLibrary;

/// <summary>
/// Отрезок целых чисел от From до To включительно.
/// </summary>
public class NumberRange
{
    public int From { get; }

    public int To { get; }

    public NumberRange(int from, int to)
    {
        if (from > to)
            throw new ArgumentOutOfRangeException(nameof(from), "Левая граница больше правой.");

        From = from;
        To = to;
    }

    /// <summary>Проверяет, входит ли значение в отрезок.</summary>
    public bool Contains(int value)
    {
        return value >= From && value <= To;
    }
}
