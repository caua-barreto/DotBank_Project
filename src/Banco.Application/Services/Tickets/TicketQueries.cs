using Banco.Application.Interfaces.Tickets;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Tickets;

// CONSULTAS DE INVESTIMENTO: só lê dados, não altera nada.
// Ferramenta: tickets, que busca investimentos no banco.
// customers: só para conferir se o cliente existe nas consultas por cliente.
public class TicketQueries(ITicketRepository tickets, ICustomerRepository customers) : ITicketQueries
{
    // todos os investimentos
    public async Task<IReadOnlyList<TicketResponse>> ListAsync(CancellationToken ct = default) =>
        (await tickets.ListAsync(ct)).Select(t => t.ToResponse()).ToList();

    // um investimento pelo ID (null se não existir)
    public async Task<TicketResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await tickets.GetByIdAsync(id, ct))?.ToResponse();

    // investimentos de um cliente (null se o cliente não existir: o controller responde 404)
    public async Task<IReadOnlyList<TicketResponse>?> ListByCustomerAsync(int customerId, CancellationToken ct = default)
    {
        if (await customers.GetByIdAsync(customerId, ct) is null)
            return null;

        return (await tickets.ListByCustomerAsync(customerId, ct)).Select(t => t.ToResponse()).ToList();
    }
}
