namespace TextFilterApp;

public class VowelInMiddleFilter : ITextFilter
{
    public bool ShouldFilterOut(string word)
    {
        if (string.IsNullOrEmpty(word)) return false;

        int length = word.Length;
        int midIndex = length / 2;
        
        string midChars = length % 2 == 0 
            ? word.Substring(midIndex - 1, 2) 
            : word.Substring(midIndex, 1);
            
        foreach (char c in midChars)
        {
            if (IsVowel(c))
            {
                return true;
            }
        }
        
        return false;
    }
    
    private bool IsVowel(char c)
    {
        char lower = char.ToLowerInvariant(c);
        return lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u';
    }
}
