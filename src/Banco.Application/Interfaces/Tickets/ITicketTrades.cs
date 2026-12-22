using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Tickets;

public interface ITicketTrades
{
    // primeira compra de um ativo
    Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken ct = default);

    // compra mais unidades de um investimento que já existe
    Task<TicketResponse?> BuyAsync(int ticketId, TicketTradeRequest request, CancellationToken ct = default);

    // vende unidades: a quantidade diminui e o dinheiro entra na conta
    Task<TicketResponse?> SellAsync(int ticketId, TicketTradeRequest request, CancellationToken ct = default);
}
