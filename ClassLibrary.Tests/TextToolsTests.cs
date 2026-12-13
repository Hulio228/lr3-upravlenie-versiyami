namespace ClassLibrary.Tests;

public class TextToolsTests
{
    private readonly TextTools tools = new();

    [Fact]
    public void CountWords_CountsSeparatedWords()
    {
        Assert.Equal(0, tools.CountWords(null));
        Assert.Equal(0, tools.CountWords("   "));
        Assert.Equal(3, tools.CountWords("один  два\nтри"));
    }

    [Fact]
    public void ReverseWords_ReversesOrder()
    {
        Assert.Equal("", tools.ReverseWords(null));
        Assert.Equal("", tools.ReverseWords("  "));
        Assert.Equal("три два один", tools.ReverseWords("один  два\nтри"));
    }

    [Fact]
    public void CountLetters_IgnoresDigitsAndSpaces()
    {
        Assert.Equal(0, tools.CountLetters(null));
        Assert.Equal(0, tools.CountLetters("12 -"));
        Assert.Equal(4, tools.CountLetters("Аб-12 вг"));
    }
}
