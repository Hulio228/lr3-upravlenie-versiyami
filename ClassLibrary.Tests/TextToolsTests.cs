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
}
