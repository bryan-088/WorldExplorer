namespace WorldExplorer.Services;

// All user settings, saved with Preferences
public static class AppSettings
{
    public static bool DarkTheme
    {
        get => Preferences.Get("dark", false);
        set => Preferences.Set("dark", value);
    }

    public static bool UseSquareMiles
    {
        get => Preferences.Get("miles", false);
        set => Preferences.Set("miles", value);
    }

    public static bool RememberFilters
    {
        get => Preferences.Get("remember", true);
        set => Preferences.Set("remember", value);
    }

    public static int QuestionCount
    {
        get => Preferences.Get("questions", 10);
        set => Preferences.Set("questions", value);
    }

    public static string Difficulty
    {
        get => Preferences.Get("difficulty", "Medium");
        set => Preferences.Set("difficulty", value);
    }

    public static void ApplyTheme()
    {
        if (Application.Current != null)
            Application.Current.UserAppTheme = DarkTheme ? AppTheme.Dark : AppTheme.Light;
    }

    public static string FormatArea(double km2)
    {
        if (km2 <= 0)
            return "Not available";
        return UseSquareMiles ? $"{km2 * 0.386102:N0} sq mi" : $"{km2:N0} km²";
    }
}
