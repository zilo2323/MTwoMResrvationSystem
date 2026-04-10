using MTwoMResrvationSystem.BlazorUI.Models;

namespace MTwoMResrvationSystem.BlazorUI.Services;

public class LoanService(HttpClient http)
{
    public async Task<List<ActiveLoanDto>> GetActiveLoansAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<List<ActiveLoanDto>>("api/loans/active", ct) ?? [];

    public async Task<int> CheckoutAsync(CheckoutRequest request, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("api/loans/checkout", request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<int>(ct);
    }

    public async Task ReturnAsync(int loanId, CancellationToken ct = default)
    {
        var response = await http.PostAsync($"api/loans/{loanId}/return", null, ct);
        response.EnsureSuccessStatusCode();
    }
}
