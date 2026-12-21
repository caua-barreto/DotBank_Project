using Banco.Infrastructure.Persistence;
using Banco.Interface.Entities;
using Banco.Interface.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banco.Infrastructure.Repositories;

public class TransactionRepository(AppDbContext db) : ITransactionRepository
{
    public async Task<IReadOnlyList<Transaction>> ListAsync(CancellationToken ct = default) =>
        await db.Transactions.AsNoTracking().OrderByDescending(x => x.Date).ToListAsync(ct);

    public Task<Transaction?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Transactions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Transaction transaction, CancellationToken ct = default)
    {
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync(ct);
    }

    public void Add(Transaction transaction) => db.Transactions.Add(transaction);

    public async Task<IReadOnlyList<Transaction>> ListByAccountAsync(int accountId, CancellationToken ct = default) =>
        await db.Transactions.AsNoTracking()
            .Where(x => x.AccountId == accountId)
            .OrderByDescending(x => x.Date)
            .ToListAsync(ct);
}
