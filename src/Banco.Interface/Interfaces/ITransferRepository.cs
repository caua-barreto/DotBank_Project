using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface ITransferRepository
{
    Task<IReadOnlyList<Transfer>> ListAsync(CancellationToken ct = default);
    Task<Transfer?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Transfer transfer, CancellationToken ct = default);
}
