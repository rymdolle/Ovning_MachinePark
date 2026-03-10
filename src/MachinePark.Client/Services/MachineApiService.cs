using MachinePark.Client.Models;
using System.Net.Http.Json;
using MachinePark.Application.Dto;

namespace MachinePark.Client.Services;

public class MachineApiService : IMachineApiService
{
    private readonly HttpClient _httpClient;

    public MachineApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MachineModel>> GetAllMachinesAsync()
    {
        var response = await _httpClient.GetAsync("api/machines");
        if (!response.IsSuccessStatusCode)
            return [];
        var result = await response.Content.ReadFromJsonAsync<PagedResultDto<MachineDto>>();
        return result?.Items
            .Select(s => new MachineModel
            {
                Id = s.Id,
                Name = s.Name,
                IsOnline = s.IsOnline,
                LastData = s.LastData ?? string.Empty,
                LastUpdated = s.LastUpdated,
            })
            .ToList() ?? [];
    }

    public async Task<MachineModel?> AddMachineAsync(string name)
    {
        var response = await _httpClient.PostAsJsonAsync("api/machines",
            new AddMachineRequestDto { Name = name });
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<MachineModel>();
        }
        return null;
    }

    public async Task<bool> RemoveMachineAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"api/machines/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> StartMachineAsync(Guid id)
    {
        var response = await _httpClient.PostAsync($"api/machines/{id}/start", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> StopMachineAsync(Guid id)
    {
        var response = await _httpClient.PostAsync($"api/machines/{id}/stop", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateMachineDataAsync(Guid id, string data)
    {
        var response = await _httpClient.PatchAsJsonAsync($"api/machines/{id}",
            new UpdateMachineDataRequestDto { Data = data });
        return response.IsSuccessStatusCode;
    }
}
