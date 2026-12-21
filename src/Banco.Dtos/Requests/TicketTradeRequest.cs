namespace Banco.Dtos.Requests;

// comprar ou vender um investimento: qual conta e quantas unidades
public record TicketTradeRequest(
    int AccountId,
    decimal Quantity);
