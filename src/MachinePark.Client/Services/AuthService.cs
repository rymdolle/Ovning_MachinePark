using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace MachinePark.Client.Services;

public class AuthService
{
    private readonly HttpClient _authClient;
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
        _authClient = factory.CreateClient("Auth");
        _tokenProvider = tokenProvider;
    }

    public async Task<bool> Login(string username, string password)
    {
        // Obtain the JWT from the Identity API
        var response = await _authClient.PostAsJsonAsync("api/v1/auth/token",
            new { username, password });
        if (!response.IsSuccessStatusCode)
            return false;

        response.EnsureSuccessStatusCode();

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
        if (tokenResponse is null)
            return false;

        // attaching to API requests
        _tokenProvider.AccessToken = tokenResponse.Token;

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, username),
        ], "Custom Authentication");

        CurrentUser = new ClaimsPrincipal(identity);
        return true;
    }

    public void Logout()
    {
        _tokenProvider.ClearToken();
        var anonymous = new ClaimsPrincipal();
        CurrentUser = anonymous;
    }

    // DTO for the token response from the API
    private record TokenResponse(string Token);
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
