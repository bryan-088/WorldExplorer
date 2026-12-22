using WorldExplorer.Services;

namespace WorldExplorer;

public partial class SettingsPage : ContentPage
{
    bool loading = true; // stops saving while the controls are being filled

    public SettingsPage()
    {
        InitializeComponent();

        CountPicker.ItemsSource = new List<int> { 5, 10, 20 };
        DifficultyPicker.ItemsSource = new List<string> { "Easy", "Medium", "Hard" };

        DarkSwitch.IsToggled = AppSettings.DarkTheme;
        MilesSwitch.IsToggled = AppSettings.UseSquareMiles;
        RememberSwitch.IsToggled = AppSettings.RememberFilters;
        CountPicker.SelectedItem = AppSettings.QuestionCount;
        DifficultyPicker.SelectedItem = AppSettings.Difficulty;

        loading = false;
    }

    void OnSettingChanged(object? sender, EventArgs e)
    {
        if (loading)
            return;

        AppSettings.DarkTheme = DarkSwitch.IsToggled;
        AppSettings.UseSquareMiles = MilesSwitch.IsToggled;
        AppSettings.RememberFilters = RememberSwitch.IsToggled;

        if (CountPicker.SelectedItem is int count)
            AppSettings.QuestionCount = count;
        if (DifficultyPicker.SelectedItem is string difficulty)
            AppSettings.Difficulty = difficulty;

        AppSettings.ApplyTheme();
    }

    async void OnRefreshClicked(object? sender, EventArgs e)
    {
        try
        {
            StatusLabel.Text = "Downloading...";
            var countries = await CountryService.DownloadAsync();
            StatusLabel.Text = $"Saved {countries.Count} countries. Restart the app to see changes.";
        }
        catch (Exception)
        {
            StatusLabel.Text = "Download failed. Your saved data has been kept.";
        }
    }
}
