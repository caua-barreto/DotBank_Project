using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Frontend.Services;

// Transferências: api/transfers
public class TransferApiClient(HttpClient http) : ApiClientBase(http)
{
    public Task<List<TransferResponse>> ListAsync(CancellationToken ct = default) =>
        GetListAsync<TransferResponse>("api/transfers", ct);

    public Task<TransferResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        GetOrNullAsync<TransferResponse>($"api/transfers/{id}", ct);

    // sem saldo NÃO dá erro: volta com Status "Failed" e o motivo em FailureReason
    public Task<TransferResponse> CreateAsync(CreateTransferRequest request, CancellationToken ct = default) =>
        PostAsync<TransferResponse>("api/transfers", request, ct);
}
