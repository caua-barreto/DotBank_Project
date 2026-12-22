using Banco.Infrastructure.Persistence;
using Banco.Interface.Entities;
using Banco.Interface.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banco.Infrastructure.Repositories;

public class LoanRepository(AppDbContext db) : ILoanRepository
{
    public async Task<IReadOnlyList<Loan>> ListAsync(CancellationToken ct = default) =>
        await db.Loans.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public Task<Loan?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Loans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Loan loan, CancellationToken ct = default)
    {
        db.Loans.Add(loan);
        await db.SaveChangesAsync(ct);
    }

    public Task<Loan?> GetForUpdateAsync(int id, CancellationToken ct = default) =>
        db.Loans.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);

    public async Task<IReadOnlyList<Loan>> ListByCustomerAsync(int customerId, CancellationToken ct = default) =>
        await db.Loans.AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
}
