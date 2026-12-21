using System.Text.Json;

namespace WorldExplorer.Services;

// Favourite country names, saved as a small JSON file
public static class FavouritesService
{
    static string FilePath => Path.Combine(FileSystem.AppDataDirectory, "favourites.json");

    public static List<string> Load()
    {
        if (!File.Exists(FilePath))
            return new();
        return JsonSerializer.Deserialize<List<string>>(File.ReadAllText(FilePath)) ?? new();
    }

    public static bool IsFavourite(string name) => Load().Contains(name);

    // Adds the country if missing, otherwise removes it
    public static void Toggle(string name)
    {
        var list = Load();
        if (!list.Remove(name))
            list.Add(name);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(list));
    }
}
