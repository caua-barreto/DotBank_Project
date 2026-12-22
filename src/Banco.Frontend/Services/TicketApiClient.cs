using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Frontend.Services;

// Investimentos: api/tickets
public class TicketApiClient(HttpClient http) : ApiClientBase(http)
{
    public Task<List<TicketResponse>> ListAsync(CancellationToken ct = default) =>
        GetListAsync<TicketResponse>("api/tickets", ct);

    public Task<TicketResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        GetOrNullAsync<TicketResponse>($"api/tickets/{id}", ct);

    // investimentos de um cliente; null se o cliente não existir
    public Task<List<TicketResponse>?> ListByCustomerAsync(int customerId, CancellationToken ct = default) =>
        GetOrNullAsync<List<TicketResponse>>($"api/tickets/by-customer/{customerId}", ct);

    // primeira compra de um ativo
    public Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken ct = default) =>
        PostAsync<TicketResponse>("api/tickets", request, ct);

    public Task<TicketResponse> BuyAsync(int id, TicketTradeRequest request, CancellationToken ct = default) =>
        PostAsync<TicketResponse>($"api/tickets/{id}/buy", request, ct);

    public Task<TicketResponse> SellAsync(int id, TicketTradeRequest request, CancellationToken ct = default) =>
        PostAsync<TicketResponse>($"api/tickets/{id}/sell", request, ct);
}
