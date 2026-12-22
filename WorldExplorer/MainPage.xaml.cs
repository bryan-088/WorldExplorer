using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer;

public partial class MainPage : ContentPage
{
    List<Country> allCountries = new();

    public MainPage()
    {
        InitializeComponent();

        RegionPicker.ItemsSource = new List<string>
            { "All", "Africa", "Americas", "Antarctic", "Asia", "Europe", "Oceania" };
        SortPicker.ItemsSource = new List<string> { "Name", "Population", "Area" };

        // Restore the last used filters, if the user wants that
        bool remember = AppSettings.RememberFilters;
        string region = remember ? Preferences.Get("region", "All") : "All";
        string sort = remember ? Preferences.Get("sort", "Name") : "Name";
        RegionPicker.SelectedItem = region;
        SortPicker.SelectedItem = sort;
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

    async void OnCountrySelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Country country)
            return;

        CountryList.SelectedItem = null; // so it can be tapped again
        await Navigation.PushAsync(new DetailPage(country));
    }

    void ShowCountries()
    {
        string text = Search.Text?.Trim() ?? "";

        string region = RegionPicker.SelectedItem as string ?? "All";
        string sort = SortPicker.SelectedItem as string ?? "Name";
        Preferences.Set("region", region);
        Preferences.Set("sort", sort);

        var query = allCountries
            .Where(c => c.DisplayName.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(c => region == "All" || c.Region == region);

        // Population and area show the biggest first
        query = sort switch
        {
            "Population" => query.OrderByDescending(c => c.Population),
            "Area" => query.OrderByDescending(c => c.Area),
            _ => query.OrderBy(c => c.DisplayName)
        };

        var results = query.ToList();

        CountryList.ItemsSource = results;
        StatusLabel.Text = $"{results.Count} countries";
    }
}
