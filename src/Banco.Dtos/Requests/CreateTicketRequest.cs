namespace Banco.Dtos.Requests;

public record CreateTicketRequest(
    int CustomerId,
    int AccountId,   // conta que paga a compra
    string Type,     // "Cdb", "Dollar" ou "Btc"
    decimal Quantity);
