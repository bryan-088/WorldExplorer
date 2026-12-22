using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services;

public static class ResultsService
{
    static string FilePath => Path.Combine(FileSystem.AppDataDirectory, "results.json");

    public static List<QuizResult> Load()
    {
        if (!File.Exists(FilePath))
            return new();
        return JsonSerializer.Deserialize<List<QuizResult>>(File.ReadAllText(FilePath)) ?? new();
    }

    public static void Add(QuizResult result)
    {
        var list = Load();
        list.Add(result);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(list));
    }
}
