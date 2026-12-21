namespace Banco.Dtos.Requests;

public record CreateTicketRequest(
    int CustomerId,
    string Type, // "Cdb", "Dollar" ou "Btc"
    decimal Quantity,
    decimal UnitPrice);
