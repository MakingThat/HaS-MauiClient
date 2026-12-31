using System.Diagnostics;
using System.Threading.Tasks;

namespace HaS_MauiClient;

public partial class AuthPage : ContentPage
{
    bool _checkedSession;
    
    public AuthPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await RunAsync(async () =>
        {
            await ShowUserAsync();

            if (_checkedSession) return;
            _checkedSession = true;

            if (await Auth.Service.GetUsernameAsync() is not null)
            {
                Debug.WriteLine("[Auth] Saved session found, skipping login");
                await GoToLobbyAsync();
            }
        });
    }

    private async void OnStartClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(MapPage));
    
    Task GoToLobbyAsync() => Shell.Current.GoToAsync(nameof(LobbyPage));

    async void OnLoginClicked(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (!await Auth.Service.LoginAsync("discord"))
        {
            StatusLabel.Text = "Login failed";
            return;
        }
        await ShowUserAsync();
        await GoToLobbyAsync();
    });

    void OnLogoutClicked(object? sender, EventArgs e)
    {
        Auth.Service.Logout();
        StatusLabel.Text = "Not logged in";
    }

    async Task ShowUserAsync()
    {
        var name = await Auth.Service.GetUsernameAsync();
        StatusLabel.Text = name is null ? "Not logged in" : $"Hi, {name}";
    }

    async Task RunAsync(Func<Task> action)
    {
        try { await action(); }
        catch (TaskCanceledException ex)
        {
            Debug.WriteLine($"[Auth] Cancelled or timed out: {ex.Message}");
            StatusLabel.Text = "Cancelled or timed out";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Auth] Error: {ex}");
            StatusLabel.Text = "Couldn't connect";
        }
    }
}