namespace Banco.Dtos.Responses;

public record LoanResponse(
    int Id,
    int CustomerId,
    decimal CreditLimit,
    decimal Debt,
    decimal CurrentDebt, // dívida de hoje, com juros pendentes
    string Status,
    decimal Rate, // ao mês: 0.05 = 5%
    DateTime? StartDate,
    DateTime? LastInterestDate);
