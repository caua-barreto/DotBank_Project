using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Tickets;

public interface ITicketQueries
{
    // todos os investimentos
    Task<IReadOnlyList<TicketResponse>> ListAsync(CancellationToken ct = default);

    // um investimento pelo ID (null se não existir)
    Task<TicketResponse?> GetByIdAsync(int id, CancellationToken ct = default);

    // investimentos de um cliente (null se o cliente não existir: o controller responde 404)
    Task<IReadOnlyList<TicketResponse>?> ListByCustomerAsync(int customerId, CancellationToken ct = default);
}
