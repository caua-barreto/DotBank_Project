using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface ITransactionRepository
{
    Task<IReadOnlyList<Transaction>> ListAsync(CancellationToken ct = default);
    Task<Transaction?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Transaction transaction, CancellationToken ct = default);

    // só marca para gravar; quem grava é o próximo SaveChanges
    void Add(Transaction transaction);

    // extrato de uma conta, da mais nova para a mais antiga
    Task<IReadOnlyList<Transaction>> ListByAccountAsync(int accountId, CancellationToken ct = default);
}
