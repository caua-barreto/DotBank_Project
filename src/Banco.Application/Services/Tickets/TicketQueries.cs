using Banco.Application.Interfaces.Tickets;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Tickets;

// CONSULTAS DE INVESTIMENTO: só lê dados, não altera nada.
// Ferramenta: tickets, que busca investimentos no banco.
public class TicketQueries(ITicketRepository tickets) : ITicketQueries
{
    // todos os investimentos
    public async Task<IReadOnlyList<TicketResponse>> ListAsync(CancellationToken ct = default) =>
        (await tickets.ListAsync(ct)).Select(t => t.ToResponse()).ToList();

    // um investimento pelo ID (null se não existir)
    public async Task<TicketResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await tickets.GetByIdAsync(id, ct))?.ToResponse();
}
