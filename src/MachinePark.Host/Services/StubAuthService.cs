using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace MachinePark.Host.Services;

public class StubAuthService : AuthenticationStateProvider
{
    /// <summary>
    ///     Stub implementation of the authentication state provider that always returns an unauthenticated user. This is used
    ///     in the host project to avoid authentication issues when running the application without a real authentication
    ///     mechanism.
    /// </summary>
    /// <returns></returns>
    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
    }
}