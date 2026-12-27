namespace HaS_MauiClient;

public partial class DiscordLoginView : ContentView
{
    // Subscribe to this from your page to move on after login
    public event EventHandler? LoggedIn;

    public DiscordLoginView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await RunAsync(ShowUserAsync);
    }

    async void OnLoginClicked(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (!await Auth.Service.LoginAsync())
        {
            StatusLabel.Text = "Login failed";
            return;
        }
        await ShowUserAsync();
        LoggedIn?.Invoke(this, EventArgs.Empty);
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
        catch (TaskCanceledException) { StatusLabel.Text = "Cancelled or timed out"; }
        catch (Exception) { StatusLabel.Text = "Couldn't connect"; }
    }
}
