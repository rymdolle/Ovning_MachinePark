using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace MachinePark.Client.Services;

public class AuthService : AuthenticationStateProvider
{
    public event Action<ClaimsPrincipal>? UserChanged;
    public ClaimsPrincipal CurrentUser {
        get => field ?? new ClaimsPrincipal();
        set
        {
            field = value;
            UserChanged?.Invoke(field);
        }
    }
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var identity = new ClaimsIdentity();
        var user = new ClaimsPrincipal(identity);

        return Task.FromResult(new AuthenticationState(user));
    }

    public void AuthenticateUser(string username)
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, username),
        ], "Custom Authentication");

        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    public void Logout()
    {
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymous)));
    }
}
