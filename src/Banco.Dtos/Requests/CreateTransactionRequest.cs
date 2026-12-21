namespace Banco.Dtos.Requests;

public record CreateTransactionRequest(
    int AccountId,
    decimal Amount,
    string Description,
    string Type, // "Income" ou "Expense"
    DateTime Date,
    string? Category = null); // Salary, Food, Transport, Housing, Health, Leisure, Other ou vazio
