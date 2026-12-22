namespace Banco.Dtos.Requests;

/// <summary>Comprar ou vender unidades de um investimento que já existe, ao preço atual do ativo.</summary>
/// <param name="AccountId">ID da conta que paga a compra ou recebe a venda. Precisa ser do mesmo cliente do investimento.</param>
/// <param name="Quantity">Quantidade de unidades, maior que zero. Na venda, não pode passar do que o cliente tem.</param>
public record TicketTradeRequest(
    int AccountId,
    decimal Quantity);
