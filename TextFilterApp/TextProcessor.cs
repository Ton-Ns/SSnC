using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TextFilterApp;

public class TextProcessor
{
    private readonly IEnumerable<ITextFilter> _filters;

    public TextProcessor(IEnumerable<ITextFilter> filters)
    {
        _filters = filters ?? Enumerable.Empty<ITextFilter>();
    }

    public string Process(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        
        return Regex.Replace(text, @"[a-zA-Z]+", match =>
        {
            string word = match.Value;
            bool filterOut = _filters.Any(f => f.ShouldFilterOut(word));
            return filterOut ? string.Empty : word;
        });
    }
}
