using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Tickets;

public interface ITicketQueries
{
    // todos os investimentos
    Task<IReadOnlyList<TicketResponse>> ListAsync(CancellationToken ct = default);

    // um investimento pelo ID (null se não existir)
    Task<TicketResponse?> GetByIdAsync(int id, CancellationToken ct = default);
}
