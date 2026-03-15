using System.Net;
using System.Net.Http.Headers;

namespace MachinePark.Client.Services;

public class TokenProvider(TokenService tokenService) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var accessToken = await tokenService.GetAccessTokenAsync(ct);
        if (accessToken is null)
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return await base.SendAsync(request, ct);
    }
}
