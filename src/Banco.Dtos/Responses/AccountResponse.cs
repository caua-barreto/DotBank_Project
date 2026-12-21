namespace Banco.Dtos.Responses;

public record AccountResponse(
    int Id,
    int CustomerId,
    string Number,
    string Type,
    string Status,
    decimal Balance,
    decimal CreditLimit,
    DateTime CreatedDate);
