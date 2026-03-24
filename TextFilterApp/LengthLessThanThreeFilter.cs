namespace TextFilterApp;

public class LengthLessThanThreeFilter : ITextFilter
{
    public bool ShouldFilterOut(string word)
    {
        if (string.IsNullOrEmpty(word)) return false;
        return word.Length < 3;
    }
}
