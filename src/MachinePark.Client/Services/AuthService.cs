using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace MachinePark.Client.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly TokenProvider _tokenProvider;

    public event Action<ClaimsPrincipal>? UserChange;
    public ClaimsPrincipal CurrentUser
    {
        get => field ?? new ClaimsPrincipal();
        set
        {
            field = value;
            UserChange?.Invoke(CurrentUser);
        }
    }

    public AuthService(IHttpClientFactory factory, TokenProvider tokenProvider)
    {
        // Uses the default HttpClient (relative to the host origin) to reach /auth/me
        _httpClient = factory.CreateClient("Host");
        _tokenProvider = tokenProvider;
    }

    /// <summary>
    /// Called once on WASM startup. Hits /auth/me — if the session cookie is valid
    /// the server returns the JWT and username so we can hydrate TokenProvider and
    /// the client-side ClaimsPrincipal without the user having to log in again.
    /// </summary>
    public async Task InitializeAsync()
    {
        try
        {
            var me = await _httpClient.GetFromJsonAsync<MeResponse>("auth/me");
            if (me is null) return;

            _tokenProvider.AccessToken = me.Token;

            var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, me.Username),
            ], "Cookie");

            CurrentUser = new ClaimsPrincipal(identity);
        }
        catch
        {
            CurrentUser = new ClaimsPrincipal();
        }
    }

    public void Logout()
    {
        _tokenProvider.ClearToken();
        CurrentUser = new ClaimsPrincipal();
    }

    private record MeResponse(string Username, string Token);
}

public class StateProvider : AuthenticationStateProvider
{
    private AuthenticationState _state;

    public StateProvider(AuthService service)
    {
        _state = new AuthenticationState(service.CurrentUser);
        service.UserChange += user =>
        {
            _state = new AuthenticationState(user);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        };
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(_state);
}
