using MachinePark.Client.Dto;

namespace MachinePark.Client.Interfaces;

public interface IHostApiService
{
    public Task<MeResponse?> GetMeAsync(CancellationToken ct = default);

    public Task<HttpResponseMessage> RefreshTokenAsync(CancellationToken ct = default);
}
