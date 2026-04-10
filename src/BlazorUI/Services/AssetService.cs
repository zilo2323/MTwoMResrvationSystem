using MTwoMResrvationSystem.BlazorUI.Models;
using System.Net.Http.Json;

namespace MTwoMResrvationSystem.BlazorUI.Services;

public class AssetService(HttpClient http)
{
    public async Task<List<AssetDto>> GetAllAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<List<AssetDto>>("api/assets", ct) ?? [];

    public async Task<int> CreateAsync(CreateAssetRequest request, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("api/assets", request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>(ct);
    }
}
