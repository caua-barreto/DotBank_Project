namespace Banco.Dtos.Responses;

/// <summary>Um investimento de um cliente (CDB, dólar ou bitcoin).</summary>
/// <param name="Id">Identificador gerado pelo sistema.</param>
/// <param name="CustomerId">ID do cliente dono do investimento.</param>
/// <param name="Type">Ativo: Cdb, Dollar ou Btc.</param>
/// <param name="Quantity">Quantidade de unidades que o cliente tem.</param>
/// <param name="UnitPrice">Preço de uma unidade na última compra ou venda, em reais.</param>
/// <param name="Balance">Valor do investimento em reais: preço da unidade x quantidade.</param>
/// <param name="CreatedDate">Quando o investimento foi aberto (UTC).</param>
public record TicketResponse(
    int Id,
    int CustomerId,
    string Type,
    decimal Quantity,
    decimal UnitPrice,
    decimal Balance,
    DateTime CreatedDate);
