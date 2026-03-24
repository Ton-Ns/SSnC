using System;

namespace TextFilterApp;

public class ContainsLetterTFilter : ITextFilter
{
    public bool ShouldFilterOut(string word)
    {
        if (string.IsNullOrEmpty(word)) return false;
        return word.Contains("t", StringComparison.OrdinalIgnoreCase);
    }
}
