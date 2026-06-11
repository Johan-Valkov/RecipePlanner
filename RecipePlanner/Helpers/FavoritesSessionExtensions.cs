using System.Text.Json;

namespace RecipePlanner.Helpers;

public static class FavoritesSessionExtensions
{
    private const string Key = "Favorites";

    public static List<int> GetFavorites(this ISession session)
    {
        var json = session.GetString(Key);
        if (string.IsNullOrEmpty(json)) return new List<int>();
        return JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
    }

    public static void SaveFavorites(this ISession session, List<int> ids)
    {
        session.SetString(Key, JsonSerializer.Serialize(ids));
    }
}