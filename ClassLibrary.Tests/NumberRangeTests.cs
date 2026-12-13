namespace ClassLibrary.Tests;

public class NumberRangeTests
{
    [Fact]
    public void Contains_IncludesBounds()
    {
        var range = new NumberRange(1, 3);

        Assert.True(range.Contains(1));
        Assert.True(range.Contains(2));
        Assert.True(range.Contains(3));
        Assert.False(range.Contains(0));
        Assert.False(range.Contains(4));
    }

    [Fact]
    public void Constructor_RejectsInvertedBounds()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new NumberRange(5, 1));
    }

    [Fact]
    public void Width_CountsInclusiveBounds()
    {
        Assert.Equal(1, new NumberRange(4, 4).Width());
        Assert.Equal(3, new NumberRange(1, 3).Width());
    }

    [Fact]
    public void Clamp_LimitsValueToBounds()
    {
        var range = new NumberRange(1, 3);

        Assert.Equal(1, range.Clamp(0));
        Assert.Equal(2, range.Clamp(2));
        Assert.Equal(3, range.Clamp(9));
    }
}
