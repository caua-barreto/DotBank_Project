using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces;

public interface ITicketService
{
    Task<IReadOnlyList<TicketResponse>> ListAsync(CancellationToken ct = default);
    Task<TicketResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken ct = default);

    Task<TicketResponse?> BuyAsync(int ticketId, TicketTradeRequest request, CancellationToken ct = default);
    Task<TicketResponse?> SellAsync(int ticketId, TicketTradeRequest request, CancellationToken ct = default);
}
