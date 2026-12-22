using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Frontend.Services;

// Contas: api/accounts
public class AccountApiClient(HttpClient http) : ApiClientBase(http)
{
    public Task<List<AccountResponse>> ListAsync(CancellationToken ct = default) =>
        GetListAsync<AccountResponse>("api/accounts", ct);

    public Task<AccountResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        GetOrNullAsync<AccountResponse>($"api/accounts/{id}", ct);

    // contas de um cliente; null se o cliente não existir
    public Task<List<AccountResponse>?> ListByCustomerAsync(int customerId, CancellationToken ct = default) =>
        GetOrNullAsync<List<AccountResponse>>($"api/accounts/by-customer/{customerId}", ct);

    public Task<AccountResponse> CreateAsync(CreateAccountRequest request, CancellationToken ct = default) =>
        PostAsync<AccountResponse>("api/accounts", request, ct);

    public Task<AccountResponse> ChangeCreditLimitAsync(int id, decimal creditLimit, CancellationToken ct = default) =>
        PatchAsync<AccountResponse>($"api/accounts/{id}/credit-limit", new ChangeCreditLimitRequest(creditLimit), ct);
}
