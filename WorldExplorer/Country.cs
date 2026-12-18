namespace WorldExplorer.Models;

// Property names match the JSON (case is ignored when reading)
public class Country
{
    public string Cca3 { get; set; } = "";
    public CountryName Name { get; set; } = new();
    public List<string> Capital { get; set; } = new();
    public string Region { get; set; } = "";
    public string Subregion { get; set; } = "";
    public long Population { get; set; }
    public double Area { get; set; }
    public Flags Flags { get; set; } = new();
    public List<string> Languages { get; set; } = new();
    public List<Currency> Currencies { get; set; } = new();
    public List<string> Borders { get; set; } = new();
    public List<string> Continents { get; set; } = new();
    public List<double> Latlng { get; set; } = new();
    public bool Sovereign { get; set; }

    // Helpers for the screens, so missing data never crashes the app
    public string DisplayName => Name.Common;
    public string? FlagUrl => Flags.Png;
    public string CapitalText => Join(Capital);
    public string LanguagesText => Join(Languages);
    public string CurrenciesText => Join(Currencies.Select(c => c.Name));

    static string Join(IEnumerable<string> items)
    {
        string text = string.Join(", ", items);
        return text == "" ? "Not available" : text;
    }
}

public class CountryName
{
    public string Common { get; set; } = "";
    public string Official { get; set; } = "";
}

public class Flags
{
    public string? Png { get; set; }
}

public class Currency
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Symbol { get; set; } = "";
}
