using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services;

public static class CountryService
{
    const string Url = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";
    static readonly HttpClient client = new() { Timeout = TimeSpan.FromSeconds(20) };
    static readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

    static List<Country> countries = new();

    static string CachePath => Path.Combine(FileSystem.AppDataDirectory, "countries.json");

    // Uses memory first, then the saved file, and only then the internet
    public static async Task<List<Country>> GetCountriesAsync()
    {
        if (countries.Count > 0)
            return countries;

        if (File.Exists(CachePath))
        {
            try
            {
                countries = Parse(await File.ReadAllTextAsync(CachePath));
                return countries;
            }
            catch (JsonException)
            {
                File.Delete(CachePath); // damaged file, so download again
            }
        }

        return await DownloadAsync();
    }

    public static async Task<List<Country>> DownloadAsync()
    {
        string json = await client.GetStringAsync(Url);
        List<Country> downloaded = Parse(json);   // check it is valid before saving
        await File.WriteAllTextAsync(CachePath, json);
        countries = downloaded;
        return countries;
    }

    static List<Country> Parse(string json) =>
        JsonSerializer.Deserialize<List<Country>>(json, options) ?? new();
}
