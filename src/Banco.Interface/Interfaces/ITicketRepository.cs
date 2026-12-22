using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface ITicketRepository
{
    Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken ct = default);
    Task<Ticket?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Ticket ticket, CancellationToken ct = default);

    // busca com rastreamento, para alterar
    Task<Ticket?> GetForUpdateAsync(int id, CancellationToken ct = default);

    // grava no banco as alterações feitas nos objetos rastreados
    Task SaveChangesAsync(CancellationToken ct = default);

    // tudo de um cliente, ordenado por ID
    Task<IReadOnlyList<Ticket>> ListByCustomerAsync(int customerId, CancellationToken ct = default);
}
