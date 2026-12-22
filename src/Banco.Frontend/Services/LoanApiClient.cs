using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Frontend.Services;

// Empréstimos: api/loans
public class LoanApiClient(HttpClient http) : ApiClientBase(http)
{
    public Task<List<LoanResponse>> ListAsync(CancellationToken ct = default) =>
        GetListAsync<LoanResponse>("api/loans", ct);

    public Task<LoanResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        GetOrNullAsync<LoanResponse>($"api/loans/{id}", ct);

    // empréstimos de um cliente; null se o cliente não existir
    public Task<List<LoanResponse>?> ListByCustomerAsync(int customerId, CancellationToken ct = default) =>
        GetOrNullAsync<List<LoanResponse>>($"api/loans/by-customer/{customerId}", ct);

    public Task<LoanResponse> CreateAsync(CreateLoanRequest request, CancellationToken ct = default) =>
        PostAsync<LoanResponse>("api/loans", request, ct);

    public Task<LoanResponse> TakeAsync(int id, LoanMoneyRequest request, CancellationToken ct = default) =>
        PostAsync<LoanResponse>($"api/loans/{id}/take", request, ct);

    public Task<LoanResponse> PayAsync(int id, LoanMoneyRequest request, CancellationToken ct = default) =>
        PostAsync<LoanResponse>($"api/loans/{id}/pay", request, ct);

    public Task<LoanResponse> BlockAsync(int id, CancellationToken ct = default) =>
        PostAsync<LoanResponse>($"api/loans/{id}/block", null, ct);

    public Task<LoanResponse> UnblockAsync(int id, CancellationToken ct = default) =>
        PostAsync<LoanResponse>($"api/loans/{id}/unblock", null, ct);
}
