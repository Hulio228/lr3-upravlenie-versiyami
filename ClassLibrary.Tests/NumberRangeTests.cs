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
}
