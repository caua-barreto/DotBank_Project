namespace Banco.Dtos.Requests;

public record CreateLoanRequest(
    int CustomerId,
    decimal CreditLimit);
