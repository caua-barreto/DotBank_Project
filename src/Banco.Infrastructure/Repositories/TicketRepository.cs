using Banco.Infrastructure.Persistence;
using Banco.Interface.Entities;
using Banco.Interface.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Banco.Infrastructure.Repositories;

public class TicketRepository(AppDbContext db) : ITicketRepository
{
    public async Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken ct = default) =>
        await db.Tickets.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public Task<Ticket?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Tickets.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Ticket ticket, CancellationToken ct = default)
    {
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(ct);
    }

    public Task<Ticket?> GetForUpdateAsync(int id, CancellationToken ct = default) =>
        db.Tickets.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);

    public async Task<IReadOnlyList<Ticket>> ListByCustomerAsync(int customerId, CancellationToken ct = default) =>
        await db.Tickets.AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
}
