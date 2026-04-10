using MTwoMResrvationSystem.BlazorUI.Models;
using System.Net.Http.Json;

namespace MTwoMResrvationSystem.BlazorUI.Services;

public class ReservationService(HttpClient http)
{
    public async Task<int> CreateAsync(CreateReservationRequest request, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("api/reservations", request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>(ct);
    }

    public async Task CancelAsync(int reservationId, CancellationToken ct = default)
    {
        var response = await http.DeleteAsync($"api/reservations/{reservationId}", ct);
        response.EnsureSuccessStatusCode();
    }
}
