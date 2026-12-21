namespace Banco.Dtos.Responses;

public record TransferResponse(
    int Id,
    int FromAccountId,
    int ToAccountId,
    decimal Amount,
    string? Description,
    string Status,
    DateTime CreatedDate,
    DateTime? FinishedDate,
    string? FailureReason);
