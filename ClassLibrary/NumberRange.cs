namespace ClassLibrary;

/// <summary>
/// Отрезок целых чисел: проверка вхождения, длина и ограничение значения.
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

    /// <summary>Сколько целых чисел входит в отрезок, включая границы.</summary>
    public int Width()
    {
        return To - From + 1;
    }

    /// <summary>Возвращает значение, не выходящее за границы отрезка.</summary>
    public int Clamp(int value)
    {
        if (value < From)
            return From;
        if (value > To)
            return To;
        return value;
    }
}
