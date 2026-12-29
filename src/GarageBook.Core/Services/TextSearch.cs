namespace GarageBook.Core.Services;

public static class TextSearch
{
    /// <summary>True when every typed word appears in at least one of the fields.</summary>
    public static bool Matches(string search, params string[] fields)
    {
        var words = search.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        return words.All(word =>
            fields.Any(field => field.IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0));
    }
}
