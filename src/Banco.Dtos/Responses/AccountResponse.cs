namespace Banco.Dtos.Responses;

/// <summary>Uma conta bancária.</summary>
/// <param name="Id">Identificador gerado pelo sistema.</param>
/// <param name="CustomerId">ID do cliente dono da conta.</param>
/// <param name="Number">Número da conta (único).</param>
/// <param name="Type">Checking (corrente) ou Saving (poupança).</param>
/// <param name="Status">Online (ativa), Blocked (bloqueada) ou Closed (encerrada). Só conta Online movimenta dinheiro.</param>
/// <param name="Balance">Saldo em reais. Pode ficar negativo, até o limite de crédito.</param>
/// <param name="CreditLimit">Limite de crédito em reais, que conta como saldo disponível.</param>
/// <param name="CreatedDate">Quando a conta foi aberta (UTC).</param>
public record AccountResponse(
    int Id,
    int CustomerId,
    string Number,
    string Type,
    string Status,
    decimal Balance,
    decimal CreditLimit,
    DateTime CreatedDate);
