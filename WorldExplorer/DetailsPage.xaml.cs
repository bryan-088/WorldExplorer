using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer;

public partial class DetailPage : ContentPage
{
    readonly Country country;

    public DetailPage(Country selected)
    {
        InitializeComponent();
        country = selected;
        Title = country.DisplayName;
        NameLabel.Text = country.Name.Official;
        FlagImage.Source = country.FlagUrl;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        UpdateButton();
        var all = await CountryService.GetCountriesAsync();

        // Borders are stored as 3 letter codes, so look up each name
        var neighbours = country.Borders
            .Select(code => all.FirstOrDefault(c => c.Cca3 == code)?.DisplayName ?? code)
            .ToList();

        string population = country.Population > 0 ? $"{country.Population:N0}" : "Not available";
        string area = country.Area > 0 ? $"{country.Area:N0} km²" : "Not available";
        string location = country.Latlng.Count == 2
            ? $"{country.Latlng[0]}, {country.Latlng[1]}" : "Not available";

        InfoLabel.Text =
            $"Capital: {country.CapitalText}\n" +
            $"Region: {country.Region} {country.Subregion}\n" +
            $"Population: {population}\n" +
            $"Area: {area}\n" +
            $"Languages: {country.LanguagesText}\n" +
            $"Currencies: {country.CurrenciesText}\n" +
            $"Coordinates: {location}\n" +
            $"Borders: {(neighbours.Count > 0 ? string.Join(", ", neighbours) : "None")}";
    }

    void OnFavouriteClicked(object? sender, EventArgs e)
    {
        FavouritesService.Toggle(country.DisplayName);
        UpdateButton();
    }

    void UpdateButton()
    {
        FavouriteButton.Text = FavouritesService.IsFavourite(country.DisplayName)
            ? "★ Remove favourite" : "☆ Add to favourites";
    }
}
