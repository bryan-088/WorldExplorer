using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer;

public partial class FavouritesPage : ContentPage
{
    public FavouritesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var all = await CountryService.GetCountriesAsync();
            var names = FavouritesService.Load();
            FavouriteList.ItemsSource = all.Where(c => names.Contains(c.DisplayName)).ToList();
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Error", "Could not load countries.", "OK");
        }
    }

    async void OnCountrySelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Country country)
            return;

        FavouriteList.SelectedItem = null;
        await Navigation.PushAsync(new DetailPage(country));
    }
}
