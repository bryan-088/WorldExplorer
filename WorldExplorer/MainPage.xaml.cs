using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer;

public partial class MainPage : ContentPage
{
    List<Country> allCountries = new();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            StatusLabel.Text = "Loading...";
            allCountries = await CountryService.GetCountriesAsync();
            ShowCountries();
        }
        catch (Exception)
        {
            StatusLabel.Text = "Could not load countries. Check your internet and reopen this page.";
        }
    }

    void OnFilterChanged(object? sender, EventArgs e) => ShowCountries();

    void ShowCountries()
    {
        string text = Search.Text?.Trim() ?? "";

        var results = allCountries
            .Where(c => c.DisplayName.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.DisplayName)
            .ToList();

        CountryList.ItemsSource = results;
        StatusLabel.Text = $"{results.Count} countries";
    }
}
