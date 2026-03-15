using System.Net.Http.Headers;
using MachinePark.Client.Dto;
using MachinePark.Host.Controllers;
using MachinePark.Host.Interfaces;

namespace MachinePark.Host.Services;

public class AuthApiService(HttpClient client, ILogger<AuthApiService> logger) : IAuthApiService
{
    public async Task<HttpResponseMessage> Login(string username, string password)
    {
        return await client.PostAsJsonAsync("api/v1/auth/token", new { username, password });
    }
    public async Task<TokenResponse?> RefreshTokenAsync(string token)
    {
        logger.LogTrace("Refreshing token");
        var response = await client.PostAsJsonAsync("api/v1/auth/token/refresh", new { Token = token });

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<TokenResponse>();
    }

    public async Task<bool> VerifyTokenAsync(string token)
    {
        logger.LogTrace("Verifying token");
        var request = new HttpRequestMessage(HttpMethod.Get, "api/v1/auth/verify");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);
        return response.IsSuccessStatusCode;
    }

}
