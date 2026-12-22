using Banco.Interface.Enums;
using Banco.Interface.Rules;

namespace Banco.Interface.Entities;

public class Loan
{
    // Declarando os atributos da classe

    //=============================================================//

    public int Id {get; private set;} // gerada pelo sistema

    public int CustomerId {get; private set;} // liga com o ID do customer

    public decimal CreditLimit {get; private set;} // valor máximo que pode ser emprestado

    public decimal Debt {get; private set;}

    public LoanStatus Status {get; private set;}

    public decimal Rate {get; private set;} // taxa ao mês: 0.05 = 5%

    public DateTime? StartDate {get; private set;} // vazio enquanto não há dívida

    public DateTime? LastInterestDate {get; private set;} // até quando os juros já foram cobrados

//=============================================================//

// EF Core nesse momento
private Loan() {} // o EF-CORE usa esse construtor para montar o objeto ao ler do Postgres


// Declarando o construtor ( o ID será gerado no DataBase )
public Loan(int customerId, decimal creditLimit)
{
    if (creditLimit < 0)
        throw new ArgumentException("O limite de crédito não pode ser negativo.", nameof(creditLimit));

    Money.CheckCents(creditLimit, nameof(creditLimit)); // dinheiro: no máximo 2 casas decimais

    CustomerId = customerId;
    CreditLimit = creditLimit;
    Debt = 0;                        // todo empréstimo começa sem dívida
    Status = LoanStatus.Inactive;
}

//=============================================================//

// 1) Bloquear: não permite assumir novas dívidas
public void LoanBlock()
{
    Status = LoanStatus.Blocked;
}


// Desbloquear: volta para o status que combina com a dívida atual
public void LoanUnblock()
{
    if (Status != LoanStatus.Blocked)
        throw new InvalidOperationException($"O empréstimo {Id} não está bloqueado.");

    Status = Debt > 0 ? LoanStatus.Active : LoanStatus.Inactive;
}


// 2) Assumir uma dívida com valor inicial e taxa mensal
public void DebtTake(decimal initialDebt, decimal monthlyRate)
{
    if (Status == LoanStatus.Blocked)
        throw new InvalidOperationException($"O empréstimo {Id} está bloqueado.");

    if (Debt > 0)
        throw new InvalidOperationException($"O empréstimo {Id} já tem uma dívida em aberto.");

    if (initialDebt <= 0)
        throw new ArgumentException("O valor deve ser maior que zero.", nameof(initialDebt));

    Money.CheckCents(initialDebt, nameof(initialDebt)); // dinheiro: no máximo 2 casas decimais

    if (initialDebt > CreditLimit)
        throw new InvalidOperationException($"O valor passa do limite de crédito ({CreditLimit}).");

    if (monthlyRate < 0)
        throw new ArgumentException("A taxa não pode ser negativa.", nameof(monthlyRate));

    Debt = initialDebt;
    Rate = monthlyRate;
    StartDate = DateTime.UtcNow;
    LastInterestDate = StartDate;
    Status = LoanStatus.Active;
}


// 3) Calcular quanto a dívida vai valer depois de "months" meses (juros compostos)
// Só calcula e devolve, não altera o empréstimo
public decimal DebtCalculate(int months)
{
    if (months < 0)
        throw new ArgumentException("A quantidade de meses não pode ser negativa.", nameof(months));

    decimal total = Debt;

    for (int i = 0; i < months; i++)
        total *= 1 + Rate; // cada mês os juros incidem sobre o total do mês anterior

    return Math.Round(total, 2, MidpointRounding.AwayFromZero);
}


// Quanto o cliente deve hoje, com os juros pendentes. Só consulta, não altera
public decimal CurrentDebt() => DebtCalculate(PendingMonths());


// 4) Pagar a dívida (total ou parte dela). Mesmo bloqueado, pode pagar
public void DebtPay(decimal amount)
{
    if (amount <= 0)
        throw new ArgumentException("O valor deve ser maior que zero.", nameof(amount));

    Money.CheckCents(amount, nameof(amount)); // dinheiro: no máximo 2 casas decimais

    UpdateDebt(); // primeiro cobra os juros pendentes, depois paga

    if (amount > Debt)
        throw new InvalidOperationException($"O valor é maior que a dívida atual ({Debt}).");

    Debt -= amount;

    if (Debt == 0)
    {
        Rate = 0;
        StartDate = null;
        LastInterestDate = null;

        if (Status != LoanStatus.Blocked)   // quem estava bloqueado continua bloqueado
            Status = LoanStatus.Inactive;
    }
}

//=============================================================//
// Métodos privados de juros

// Quantos meses completos passaram e ainda não foram cobrados
private int PendingMonths()
{
    if (LastInterestDate is null)
        return 0;

    var last = LastInterestDate.Value;
    var now = DateTime.UtcNow;
    int months = (now.Year - last.Year) * 12 + now.Month - last.Month;

    if (last.AddMonths(months) > now) // o último mês ainda não fechou
        months--;

    return months;
}


// Grava no Debt os juros pendentes (bloqueado também acumula juros)
private void UpdateDebt()
{
    int months = PendingMonths();

    if (months == 0)
        return;

    Debt = DebtCalculate(months);
    LastInterestDate = LastInterestDate!.Value.AddMonths(months); // não cobra o mesmo mês duas vezes
}

}
