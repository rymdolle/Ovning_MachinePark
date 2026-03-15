using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using MachinePark.Client.Dto;
using MachinePark.Client.Interfaces;

namespace MachinePark.Client.Services;

public class TokenService(IHostApiService hostService, AuthService authService)
{
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private Task<string?>? _refreshToken;
    private string? AccessToken { get; set; }

    public async Task InitializeAsync()
    {
        try
        {
            var me = await hostService.GetMeAsync();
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
        var response = await hostService.RefreshTokenAsync(ct);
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
}
