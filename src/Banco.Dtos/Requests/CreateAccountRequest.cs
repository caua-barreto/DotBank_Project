namespace Banco.Dtos.Requests;

/// <summary>Dados para abrir uma conta nova. O limite de crédito não é informado: toda conta nasce com o limite padrão do banco.</summary>
/// <param name="CustomerId">ID do cliente dono da conta. O cliente precisa existir.</param>
/// <param name="Number">Número da conta, único no banco, de até 20 caracteres.</param>
/// <param name="Type">Tipo da conta: Checking (corrente) ou Saving (poupança).</param>
public record CreateAccountRequest(
    int CustomerId,
    string Number,
    string Type);
