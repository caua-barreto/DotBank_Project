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
}