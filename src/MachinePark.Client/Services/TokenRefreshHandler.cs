using System.Net;
using System.Net.Http.Headers;

namespace MachinePark.Client.Services;

public class TokenRefreshHandler(TokenService tokenService) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var response = await base.SendAsync(request, ct);
        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;
        var newToken = await tokenService.RefreshTokenAsync(ct);
        if (string.IsNullOrEmpty(newToken))
            return response;
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
        return await base.SendAsync(request, ct);
    }
}