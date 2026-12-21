namespace Banco.Dtos.Requests;

public record CreateAccountRequest(
    int CustomerId,
    string Number,
    string Type, // "Checking" ou "Saving"
    decimal CreditLimit);
