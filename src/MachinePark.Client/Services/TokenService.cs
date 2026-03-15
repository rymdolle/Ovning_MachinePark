using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;

namespace MachinePark.Client.Services;

public class TokenService(IHttpClientFactory factory, AuthService authService)
{
    private readonly HttpClient _client = factory.CreateClient("Host");
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private Task<string?>? _refreshToken;
    private string? AccessToken { get; set; }

    public async Task InitializeAsync()
    {
        try
        {
            var me = await _client.GetFromJsonAsync<MeResponse>("auth/me");
            if (me is null) return;

            AccessToken = me.Token;

            var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, me.Username),
            ], "Cookie");

            authService.CurrentUser = new ClaimsPrincipal(identity);
        }
        catch
        {
            authService.CurrentUser = new ClaimsPrincipal();
        }
    }

    public async Task<string?> GetAccessTokenAsync(CancellationToken ct)
    {
        if (_refreshToken is { IsCompleted: false })
            await _refreshToken;
        if (!string.IsNullOrEmpty(AccessToken))
            return AccessToken;
        return await RefreshTokenAsync(ct);
    }

    public async Task<string?> RefreshTokenAsync(CancellationToken ct)
    {
        await _refreshLock.WaitAsync(ct);
        try
        {
            if (_refreshToken == null || _refreshToken.IsCompleted)
            {
                _refreshToken = PerformRefreshAsync(ct);
            }
        }
        finally
        {
            _refreshLock.Release();
        }

        return await _refreshToken;
    }

    private async Task<string?> PerformRefreshAsync(CancellationToken ct)
    {
        var response = await _client.PostAsync("auth/refresh", null, ct);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return null;

        if (!response.IsSuccessStatusCode)
            return null;
        var body = await response.Content.ReadFromJsonAsync<RefreshTokenResponse>(ct);
        if (body == null || string.IsNullOrEmpty(body.Token))
            return null;

        AccessToken = body.Token;
        return AccessToken;
    }

    private record MeResponse(string Username, string Token);
    private record RefreshTokenResponse(string Token);
}
