namespace Banco.Dtos.Responses;

public record TicketResponse(
    int Id,
    int CustomerId,
    string Type,
    decimal Quantity,
    decimal UnitPrice,
    decimal Balance,
    DateTime CreatedDate);
