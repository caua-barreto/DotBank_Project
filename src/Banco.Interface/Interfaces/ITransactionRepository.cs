using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface ITransactionRepository
{
    Task<IReadOnlyList<Transaction>> ListAsync(CancellationToken ct = default);
    Task<Transaction?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Transaction transaction, CancellationToken ct = default);
}
