using Banco.Infrastructure.Persistence;
using Banco.Interface.Entities;
using Banco.Interface.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banco.Infrastructure.Repositories;

public class AccountRepository(AppDbContext db) : IAccountRepository
{
    public async Task<IReadOnlyList<Account>> ListAsync(CancellationToken ct = default) =>
        await db.Accounts.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public Task<Account?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Account account, CancellationToken ct = default)
    {
        db.Accounts.Add(account);
        await db.SaveChangesAsync(ct);
    }

    // sem AsNoTracking: o EF vigia o objeto e percebe as mudanças
    public Task<Account?> GetForUpdateAsync(int id, CancellationToken ct = default) =>
        db.Accounts.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);

    public Task<bool> ExistsByNumberAsync(string number, CancellationToken ct = default) =>
        db.Accounts.AnyAsync(x => x.Number == number, ct);

    public async Task<IReadOnlyList<Account>> ListByCustomerAsync(int customerId, CancellationToken ct = default) =>
        await db.Accounts.AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
}
