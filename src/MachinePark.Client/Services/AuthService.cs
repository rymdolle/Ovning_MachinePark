using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace MachinePark.Client.Services;

public class AuthService
{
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

    public void Logout()
    {
        CurrentUser = new ClaimsPrincipal();
    }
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
