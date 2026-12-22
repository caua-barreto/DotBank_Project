// Trabalhando com o rendimento da conta poupança
//
// No Brasil:
// Se Selic > 8,5% a.a.  -> rende 0,5% ao mês + TR
// Se Selic <= 8,5% a.a. -> rende 70% da Selic + TR

namespace Banco.Application.Features.Saving;


// Fatores lidos do configs.json (futuramente Selic e TR vão vir de uma API)
public record SavingsOptions
{
    public decimal Selic { get; init; }           // ao ano: 0.135 = 13,5%
    public decimal SelicLimit { get; init; }      // ao ano: 0.085 = 8,5%
    public decimal MonthlyTr { get; init; }       // ao mês: 0.0017 = 0,17%
    public int UtilDaysPerYear { get; init; } // dias úteis no ano
}


public static class SavingsCalculator
{
    // Fator de UM dia útil: saldo * fator = saldo atualizado
    public static decimal DailyFactor(SavingsOptions o)
    {
        decimal baseDaily = ToDaily(AnnualBaseRate(o), o.UtilDaysPerYear);
        decimal trDaily = ToDaily(ToAnnual(o.MonthlyTr), o.UtilDaysPerYear);

        return (1 + baseDaily) * (1 + trDaily);
    }


    // Quanto o saldo rende em um dia, com 2 casas; saldo <= 0 não rende
    public static decimal DailyYield(decimal balance, SavingsOptions o)
    {
        if (balance <= 0)
            return 0;

        return Math.Round(balance * (DailyFactor(o) - 1), 2, MidpointRounding.AwayFromZero);
    }


    // Taxa base ao ano, pela regra da poupança:
    // Selic > 8,5% -> 0,5% ao mês (convertido para ano); senão 70% da Selic
    private static decimal AnnualBaseRate(SavingsOptions o) =>
        o.Selic > o.SelicLimit
            ? ToAnnual(0.005m)
            : 0.70m * o.Selic;


    // Converte uma taxa mensal em anual (usada no 0,5% e na TR)
    private static decimal ToAnnual(decimal monthlyRate) =>
        Power(1 + monthlyRate, 12) - 1;


    // Converte uma taxa anual em taxa por dia útil
    private static decimal ToDaily(decimal annualRate, int UtilDays) =>
        Power(1 + annualRate, 1.0 / UtilDays) - 1;


    // Potência em decimal (Math.Pow só trabalha com double)
    private static decimal Power(decimal value, double exponent) =>
        (decimal)Math.Pow((double)value, exponent);
}
