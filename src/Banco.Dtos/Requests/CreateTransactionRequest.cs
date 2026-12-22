namespace Banco.Dtos.Requests;

/// <summary>Dados para lançar uma transação (depósito, saque, salário, compra...). O lançamento também muda o saldo da conta.</summary>
/// <param name="AccountId">ID da conta que recebe o lançamento. A conta precisa existir e estar ativa.</param>
/// <param name="Amount">Valor em reais, maior que zero e com no máximo 2 casas decimais. O Type diz se entra ou sai.</param>
/// <param name="Description">O que foi essa movimentação, de até 200 caracteres. Obrigatória.</param>
/// <param name="Type">Income (entrada: soma no saldo) ou Expense (saída: subtrai do saldo).</param>
/// <param name="Date">Data e hora da transação (ex.: 2026-12-01T10:00:00Z).</param>
/// <param name="Category">Categoria, opcional: Salary, Food, Transport, Housing, Health, Leisure ou Other.</param>
public record CreateTransactionRequest(
    int AccountId,
    decimal Amount,
    string Description,
    string Type,
    DateTime Date,
    string? Category = null);
