using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Frontend.Services;

// Transações (depósito, saque, extrato): api/transactions
public class TransactionApiClient(HttpClient http) : ApiClientBase(http)
{
    public Task<List<TransactionResponse>> ListAsync(CancellationToken ct = default) =>
        GetListAsync<TransactionResponse>("api/transactions", ct);

    public Task<TransactionResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        GetOrNullAsync<TransactionResponse>($"api/transactions/{id}", ct);

    // extrato de uma conta (lista vazia se não houver movimentação)
    public Task<List<TransactionResponse>> ListByAccountAsync(int accountId, CancellationToken ct = default) =>
        GetListAsync<TransactionResponse>($"api/transactions/by-account/{accountId}", ct);

    // Income = depósito/entrada; Expense = saque/saída. Muda o saldo da conta
    public Task<TransactionResponse> CreateAsync(CreateTransactionRequest request, CancellationToken ct = default) =>
        PostAsync<TransactionResponse>("api/transactions", request, ct);
}
