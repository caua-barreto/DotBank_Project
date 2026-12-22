namespace Banco.Dtos.Responses;

/// <summary>Uma movimentação no extrato de uma conta.</summary>
/// <param name="Id">Identificador gerado pelo sistema.</param>
/// <param name="AccountId">ID da conta da movimentação.</param>
/// <param name="Amount">Valor em reais, sempre positivo.</param>
/// <param name="Description">O que foi a movimentação.</param>
/// <param name="Category">Categoria (Salary, Food, Transport, Housing, Health, Leisure ou Other); vazia se não foi informada.</param>
/// <param name="Type">Income (entrada) ou Expense (saída).</param>
/// <param name="Date">Data e hora da transação (UTC).</param>
/// <param name="Month">Mês da transação (1 a 12), calculado a partir da data.</param>
/// <param name="SignedAmount">Valor com sinal: positivo na entrada e negativo na saída.</param>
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
