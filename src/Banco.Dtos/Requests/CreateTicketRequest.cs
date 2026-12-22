namespace Banco.Dtos.Requests;

/// <summary>Dados para a primeira compra de um investimento. O preço da unidade é o da configuração do banco, não vem do cliente.</summary>
/// <param name="CustomerId">ID do cliente que está investindo. O cliente precisa existir.</param>
/// <param name="AccountId">ID da conta que paga a compra. Precisa ser do mesmo cliente.</param>
/// <param name="Type">Ativo: Cdb, Dollar ou Btc.</param>
/// <param name="Quantity">Quantidade de unidades, maior que zero (aceita decimais, como 0.005 BTC).</param>
public record CreateTicketRequest(
    int CustomerId,
    int AccountId,
    string Type,
    decimal Quantity);
