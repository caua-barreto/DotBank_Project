using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Transactions;

public interface ITransactionQueries
{
    // todas as transações do banco
    Task<IReadOnlyList<TransactionResponse>> ListAsync(CancellationToken ct = default);

    // uma transação pelo ID (null se não existir)
    Task<TransactionResponse?> GetByIdAsync(int id, CancellationToken ct = default);

    // extrato de uma conta: só as transações dela, da mais nova para a mais antiga
    Task<IReadOnlyList<TransactionResponse>> ListByAccountAsync(int accountId, CancellationToken ct = default);
}
