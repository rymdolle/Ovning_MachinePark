using MachinePark.Client.Models;
using System.Net.Http.Json;
using MachinePark.Application.Dto;
using Microsoft.AspNetCore.WebUtilities;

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

    public async Task<PagedResultDto<MachineModel>> GetMachinesAsync(int offset, int count, string? filter = null, string? sort = null, string? order = null)
    {
        var query = new Dictionary<string, string?>
        {
            ["offset"] = offset.ToString(),
            ["count"] = count.ToString(),
            ["filter"] = filter,
            ["sort"] = sort,
            ["order"] = order,
        };
        var uri = QueryHelpers.AddQueryString("api/machines", query);
        var response = await _httpClient.GetAsync(uri);
        if (!response.IsSuccessStatusCode)
            return new PagedResultDto<MachineModel>();
        var result = await response.Content.ReadFromJsonAsync<PagedResultDto<MachineDto>>();
        return new PagedResultDto<MachineModel>
        {
            Offset = result?.Offset ?? 0,
            Count = result?.Count ?? 0,
            Total = result?.Total ?? 0,
            Items = result?.Items.Select(s => new MachineModel
            {
                Id = s.Id,
                Name = s.Name,
                IsOnline = s.IsOnline,
                LastData = s.LastData ?? string.Empty,
                LastUpdated = s.LastUpdated,
            }) ?? [],
        };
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
