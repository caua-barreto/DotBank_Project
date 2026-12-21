using Banco.Infrastructure.Persistence;
using Banco.Interface.Entities;
using Banco.Interface.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banco.Infrastructure.Repositories;

public class TransferRepository(AppDbContext db) : ITransferRepository
{
    public async Task<IReadOnlyList<Transfer>> ListAsync(CancellationToken ct = default) =>
        await db.Transfers.AsNoTracking().OrderByDescending(x => x.CreatedDate).ToListAsync(ct);

    public Task<Transfer?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Transfers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Transfer transfer, CancellationToken ct = default)
    {
        db.Transfers.Add(transfer);
        await db.SaveChangesAsync(ct);
    }
}
