using Xunit;
using TextFilterApp;
using System.Collections.Generic;

namespace TextFilterApp.Tests;

public class TextProcessorTests
{
    [Fact]
    public void Process_WithNoFilters_DoesNotChangeText()
    {
        var processor = new TextProcessor(new List<ITextFilter>());
        string input = "Hello world!";
        string result = processor.Process(input);
        Assert.Equal("Hello world!", result);
    }

    [Fact]
    public void Process_WithTFilter_RemovesWordsWithT()
    {
        var processor = new TextProcessor(new[] { new ContainsLetterTFilter() });
        string input = "The cat sat on the mat.";
        string result = processor.Process(input);
        
        Assert.Equal("   on  .", result); 
    }

    [Fact]
    public void Process_IntegratedFilters()
    {
        var filters = new ITextFilter[]
        {
            new VowelInMiddleFilter(),
            new LengthLessThanThreeFilter(),
            new ContainsLetterTFilter()
        };
        var processor = new TextProcessor(filters);

        string input = "the car dog by sky";
        string result = processor.Process(input);
        
        Assert.Equal("    sky", result);
    }
}
