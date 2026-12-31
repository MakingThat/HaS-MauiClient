using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;

using System.Diagnostics;

namespace HaS_MauiClient;

public interface IAuthService
{
    Task<string?> GetUsernameAsync(); // null = logged out
    Task<bool> LoginAsync( string provider );
    void Logout();
}

// No server needed: pretends the login worked
public class FakeAuthService : IAuthService
{
    public Task<string?> GetUsernameAsync() =>
        Task.FromResult(Preferences.Default.ContainsKey("fake_user") ? "TestPlayer" : null);

    public Task<bool> LoginAsync(string provider)
    {
        Debug.WriteLine("[Auth] FAKE login as TestPlayer");
        Preferences.Default.Set("fake_user", true);
        return Task.FromResult(true);
    }

    public void Logout()
    {
        Debug.WriteLine("[Auth] FAKE logout");
        Preferences.Default.Remove("fake_user");
    }
}

public class ServerAuthService : IAuthService
{
    const string Server = "https://yourserver"; // change when the server exists
    const string Redirect = "hasmauiclient://auth";
    readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };

    record Session(string Token, string Username);

    public Task<string?> GetUsernameAsync() => SecureStorage.Default.GetAsync("username");

    public async Task<bool> LoginAsync(string provider)
    {
        var verifier = Base64Url(RandomNumberGenerator.GetBytes(32));
        var challenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));

        var result = await WebAuthenticator.Default.AuthenticateAsync(
            new Uri($"{Server}/auth/login?challenge={challenge}"),
            new Uri(Redirect));

        if (!result.Properties.TryGetValue("code", out var code)) return false;

        var response = await _http.PostAsJsonAsync($"{Server}/auth/exchange",
            new { code, verifier });
        if (!response.IsSuccessStatusCode) return false;

        var session = await response.Content.ReadFromJsonAsync<Session>();
        if (session is null) return false;

        await SecureStorage.Default.SetAsync("session_token", session.Token);
        await SecureStorage.Default.SetAsync("username", session.Username);
        return true;
    }

    public void Logout()
    {
        SecureStorage.Default.Remove("session_token");
        SecureStorage.Default.Remove("username");
    }

    static string Base64Url(byte[] b) =>
        Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}

public static class Auth
{
    // Swap to new ServerAuthService() when the server is ready
    public static IAuthService Service { get; } = new FakeAuthService();
}
