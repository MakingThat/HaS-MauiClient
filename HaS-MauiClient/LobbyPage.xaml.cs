using System.Diagnostics;

namespace HaS_MauiClient;

public partial class LobbyPage : ContentPage
{
    public LobbyPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var me = await Auth.Service.GetUsernameAsync() ?? "Unknown";
            MeLabel.Text = $"Logged in as {me}";

            // FAKE list: replace with players from the server (SignalR)
            PlayerList.ItemsSource = new[] { me, "FakePlayer2", "FakePlayer3" };
            Debug.WriteLine($"[Lobby] Opened as {me}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Lobby] Error: {ex}");
            MeLabel.Text = "Couldn't load your account";
        }
    }

    async void OnLogoutClicked(object? sender, EventArgs e)
    {
        Auth.Service.Logout();
        await Navigation.PopAsync();
    }
}
