namespace Banco.Dtos.Requests;

/// <summary>Dados para abrir uma conta nova.</summary>
/// <param name="CustomerId">ID do cliente dono da conta. O cliente precisa existir.</param>
/// <param name="Number">Número da conta, único no banco, de até 20 caracteres.</param>
/// <param name="Type">Tipo da conta: Checking (corrente) ou Saving (poupança).</param>
/// <param name="CreditLimit">Limite de crédito em reais. Não pode ser negativo.</param>
public record CreateAccountRequest(
    int CustomerId,
    string Number,
    string Type,
    decimal CreditLimit);
