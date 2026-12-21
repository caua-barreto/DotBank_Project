namespace Banco.Dtos.Responses;

public record TransactionResponse(
    int Id,
    int AccountId,
    decimal Amount,
    string Description,
    string? Category,
    string Type,
    DateTime Date,
    int Month,
    decimal SignedAmount);
