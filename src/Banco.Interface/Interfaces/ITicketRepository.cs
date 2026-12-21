using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface ITicketRepository
{
    Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken ct = default);
    Task<Ticket?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Ticket ticket, CancellationToken ct = default);
}
