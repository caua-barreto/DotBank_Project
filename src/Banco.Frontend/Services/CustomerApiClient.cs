using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Frontend.Services;

// Clientes: api/customers
public class CustomerApiClient(HttpClient http) : ApiClientBase(http)
{
    public Task<List<CustomerResponse>> ListAsync(CancellationToken ct = default) =>
        GetListAsync<CustomerResponse>("api/customers", ct);

    public Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        GetOrNullAsync<CustomerResponse>($"api/customers/{id}", ct);

    public Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct = default) =>
        PostAsync<CustomerResponse>("api/customers", request, ct);

    public Task<CustomerResponse> ChangeEmailAsync(int id, string email, CancellationToken ct = default) =>
        PatchAsync<CustomerResponse>($"api/customers/{id}/email", new ChangeEmailRequest(email), ct);

    public Task<CustomerResponse> ChangeCellNumberAsync(int id, string cellNumber, CancellationToken ct = default) =>
        PatchAsync<CustomerResponse>($"api/customers/{id}/cell-number", new ChangeCellNumberRequest(cellNumber), ct);
}
