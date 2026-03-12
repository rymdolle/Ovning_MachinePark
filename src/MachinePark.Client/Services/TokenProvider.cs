using System.Net.Http.Headers;

namespace MachinePark.Client.Services;

public class TokenProvider : DelegatingHandler
{
    public string? AccessToken { get; set; }

    public void ClearToken() => AccessToken = null;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
        return base.SendAsync(request, ct);
    }
}
