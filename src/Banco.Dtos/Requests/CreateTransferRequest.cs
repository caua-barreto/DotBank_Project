namespace Banco.Dtos.Requests;

public record CreateTransferRequest(
    int FromAccountId,
    int ToAccountId,
    decimal Amount,
    string? Description = null);
