namespace TextFilterApp;

public interface ITextFilter
{
    bool ShouldFilterOut(string word);
}
