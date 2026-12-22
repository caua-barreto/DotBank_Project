using Banco.Application.Interfaces.Transactions;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Transactions;

// CONSULTAS DE TRANSAÇÃO: só lê dados (inclui o extrato de uma conta).
// Ferramenta: transactions, que busca transações no banco.
public class TransactionQueries(ITransactionRepository transactions) : ITransactionQueries
{
    // todas as transações do banco
    public async Task<IReadOnlyList<TransactionResponse>> ListAsync(CancellationToken ct = default) =>
        (await transactions.ListAsync(ct)).Select(t => t.ToResponse()).ToList();

    // uma transação pelo ID (null se não existir)
    public async Task<TransactionResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await transactions.GetByIdAsync(id, ct))?.ToResponse();

    // extrato de uma conta: só as transações dela, da mais nova para a mais antiga
    public async Task<IReadOnlyList<TransactionResponse>> ListByAccountAsync(int accountId, CancellationToken ct = default) =>
        (await transactions.ListByAccountAsync(accountId, ct)).Select(t => t.ToResponse()).ToList();
}
