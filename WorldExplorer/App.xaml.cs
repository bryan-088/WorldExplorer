using WorldExplorer.Services;

namespace WorldExplorer;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        AppSettings.ApplyTheme();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
