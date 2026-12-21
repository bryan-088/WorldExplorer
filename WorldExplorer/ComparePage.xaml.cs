using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer;

public partial class ComparePage : ContentPage
{
    public ComparePage()
    {
        InitializeComponent();
        FirstPicker.ItemDisplayBinding = new Binding(nameof(Country.DisplayName));
        SecondPicker.ItemDisplayBinding = new Binding(nameof(Country.DisplayName));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            if (FirstPicker.ItemsSource == null)
            {
                var all = await CountryService.GetCountriesAsync();
                var sorted = all.OrderBy(c => c.DisplayName).ToList();
                FirstPicker.ItemsSource = sorted;
                SecondPicker.ItemsSource = sorted;
            }
            ShowBoth();
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Error", "Could not load countries.", "OK");
        }
    }

    void OnSelectionChanged(object? sender, EventArgs e) => ShowBoth();

    void ShowBoth()
    {
        Show(FirstPicker.SelectedItem as Country, FirstFlag, FirstLabel);
        Show(SecondPicker.SelectedItem as Country, SecondFlag, SecondLabel);
    }

    static void Show(Country? country, Image flag, Label label)
    {
        if (country == null)
            return;

        flag.Source = country.FlagUrl;
        string population = country.Population > 0 ? $"{country.Population:N0}" : "Not available";
        string area = country.Area > 0 ? $"{country.Area:N0} km²" : "Not available";

        label.Text =
            $"Capital:\n{country.CapitalText}\n\n" +
            $"Region:\n{country.Region}\n\n" +
            $"Population:\n{population}\n\n" +
            $"Area:\n{area}\n\n" +
            $"Languages:\n{country.LanguagesText}\n\n" +
            $"Currencies:\n{country.CurrenciesText}";
    }
}
