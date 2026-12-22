namespace HaS_MauiClient;

public partial class AuthPage : ContentPage
{
    public AuthPage()
    {
        InitializeComponent();
    }

    private async void OnStartClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(MapPage));
}