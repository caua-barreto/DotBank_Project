namespace Banco.Application.Features.Accounts;

// Fatores lidos do configs.json
public record AccountOptions
{
    public decimal DefaultCreditLimit { get; init; } // limite de crédito de toda conta nova, em reais
}
