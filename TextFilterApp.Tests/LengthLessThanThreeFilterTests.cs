using Xunit;
using TextFilterApp;

namespace TextFilterApp.Tests;

public class LengthLessThanThreeFilterTests
{
    [Theory]
    [InlineData("a", true)]
    [InlineData("an", true)]
    [InlineData("and", false)]
    [InlineData("test", false)]
    [InlineData("", false)]
    public void ShouldFilterOut_ReturnsExpectedResult(string word, bool expectedResult)
    {
        var filter = new LengthLessThanThreeFilter();
        var result = filter.ShouldFilterOut(word);
        Assert.Equal(expectedResult, result);
    }
}
