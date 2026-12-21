using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces;

public interface ITransactionService
{
    Task<IReadOnlyList<TransactionResponse>> ListAsync(CancellationToken ct = default);
    Task<TransactionResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TransactionResponse> CreateAsync(CreateTransactionRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<TransactionResponse>> ListByAccountAsync(int accountId, CancellationToken ct = default);
}
