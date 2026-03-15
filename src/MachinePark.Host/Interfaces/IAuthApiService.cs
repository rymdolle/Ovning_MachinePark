using MachinePark.Client.Dto;
using MachinePark.Host.Controllers;

namespace MachinePark.Host.Interfaces;

public interface IAuthApiService
{
    Task<HttpResponseMessage> Login(string username, string password);
    Task<TokenResponse?> RefreshTokenAsync(string token);
    Task<bool> VerifyTokenAsync(string token);
}
