using WorldExplorer.Services;

namespace WorldExplorer;

public partial class MainPage : ContentPage
{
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
            var countries = await CountryService.GetCountriesAsync();
            CountryList.ItemsSource = countries.OrderBy(c => c.DisplayName).ToList();
            StatusLabel.Text = $"{countries.Count} countries";
        }
        catch (Exception)
        {
            StatusLabel.Text = "Could not load countries. Check your internet and reopen this page.";
        }
    }
}
