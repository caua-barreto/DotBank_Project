using Banco.Infrastructure.Persistence;
using Banco.Interface.Entities;
using Banco.Interface.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banco.Infrastructure.Repositories;

public class CustomerRepository(AppDbContext db) : ICustomerRepository
{
    public async Task<IReadOnlyList<Customer>> ListAsync(CancellationToken ct = default) =>
        await db.Customers.AsNoTracking().OrderBy(c => c.FirstName).ToListAsync(ct);

    public Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task AddAsync(Customer customer, CancellationToken ct = default)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);
    }

    public Task<Customer?> GetForUpdateAsync(int id, CancellationToken ct = default) =>
        db.Customers.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);

    public Task<bool> ExistsByCpfAsync(string cpf, CancellationToken ct = default) =>
        db.Customers.AnyAsync(x => x.Cpf == cpf, ct);

    public Task<bool> ExistsByEmailAsync(string email, int ignoreId = 0, CancellationToken ct = default) =>
        db.Customers.AnyAsync(x => x.Email == email && x.Id != ignoreId, ct);
}
