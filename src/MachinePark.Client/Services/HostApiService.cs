using System.Net.Http.Json;
using MachinePark.Client.Dto;
using MachinePark.Client.Interfaces;

namespace MachinePark.Client.Services;

public class HostApiService(HttpClient client) : IHostApiService
{
    public Task<MeResponse?> GetMeAsync(CancellationToken ct) =>
        client.GetFromJsonAsync<MeResponse>("auth/me", ct);

    public Task<HttpResponseMessage> RefreshTokenAsync(CancellationToken ct) =>
        client.PostAsync("auth/refresh", null, ct);
}
