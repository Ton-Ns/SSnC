using Xunit;
using TextFilterApp;

namespace TextFilterApp.Tests;

public class ContainsLetterTFilterTests
{
    [Theory]
    [InlineData("test", true)]
    [InlineData("Test", true)]
    [InlineData("bat", true)]
    [InlineData("BAT", true)]
    [InlineData("apple", false)]
    [InlineData("house", false)]
    [InlineData("T", true)]
    [InlineData("t", true)]
    public void ShouldFilterOut_ReturnsExpectedResult(string word, bool expectedResult)
    {
        var filter = new ContainsLetterTFilter();
        var result = filter.ShouldFilterOut(word);
        Assert.Equal(expectedResult, result);
    }
}
