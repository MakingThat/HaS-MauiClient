using Microsoft.Extensions.DependencyInjection;

namespace HaS_MauiClient;

public partial class App : Application {
    public App() {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState) {
        return new Window(new AppShell());
    }
}