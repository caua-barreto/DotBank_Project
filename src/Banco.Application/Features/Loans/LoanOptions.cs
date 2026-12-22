namespace Banco.Application.Features.Loans;

// Fatores lidos do configs.json
public record LoanOptions
{
    public decimal MonthlyRate { get; init; } // juros ao mês: 0.02 = 2%
    public decimal DefaultCreditLimit { get; init; } // limite de todo empréstimo novo, em reais
}
