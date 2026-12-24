using Microsoft.Extensions.DependencyInjection;

namespace HaS_MauiClient;

public partial class App : Application {
    public App() {
        InitializeComponent();
        UserAppTheme = AppTheme.Light; // or AppTheme.Dark
    }

    protected override Window CreateWindow(IActivationState? activationState) {
        var window = new Window(new AppShell());
        
#if WINDOWS
        window.MinimumWidth = 400;
        window.MinimumHeight = 700;
#endif
        
        return window;
    }
}