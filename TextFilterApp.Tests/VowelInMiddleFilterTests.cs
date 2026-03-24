using Xunit;
using TextFilterApp;

namespace TextFilterApp.Tests;

public class VowelInMiddleFilterTests
{
    [Theory]
    [InlineData("clean", true)]
    [InlineData("what", true)]
    [InlineData("currently", true)]
    [InlineData("the", false)]
    [InlineData("rather", false)]
    [InlineData("a", true)]
    [InlineData("e", true)]
    [InlineData("b", false)]
    [InlineData("ab", true)]
    [InlineData("bb", false)]
    public void ShouldFilterOut_ReturnsExpectedResult(string word, bool expectedResult)
    {
        var filter = new VowelInMiddleFilter();
        var result = filter.ShouldFilterOut(word);
        Assert.Equal(expectedResult, result);
    }
}
