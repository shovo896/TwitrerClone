namespace TwitterClone.Utilities.Extensions;

public static class StringExtensions
{
    public static string AddToHashTags(this string word)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(word);
        var tag = word.Trim().TrimStart('#');
        ArgumentException.ThrowIfNullOrWhiteSpace(tag);
        return $"#{tag}";
    }
}
