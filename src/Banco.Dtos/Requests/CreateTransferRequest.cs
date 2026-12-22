namespace Banco.Dtos.Requests;

/// <summary>Dados para transferir dinheiro de uma conta para outra.</summary>
/// <param name="FromAccountId">ID da conta de origem (de onde o dinheiro sai).</param>
/// <param name="ToAccountId">ID da conta de destino. Precisa ser diferente da origem.</param>
/// <param name="Amount">Valor em reais, maior que zero e com no máximo 2 casas decimais.</param>
/// <param name="Description">Descrição opcional, de até 200 caracteres.</param>
public record CreateTransferRequest(
    int FromAccountId,
    int ToAccountId,
    decimal Amount,
    string? Description = null);
