using Banco.Application.Features.Loans;
using Banco.Application.Interfaces.Loans;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Loans;

// MOVIMENTAR O EMPRÉSTIMO: pegar dinheiro emprestado e pagar a dívida.
// Ferramentas:
//   loans        -> busca e grava empréstimos
//   accounts     -> a conta que recebe ou paga o dinheiro
//   transactions -> registra no extrato
//   options      -> a taxa de juros, lida do configs.json
public class LoanPayments(
    ILoanRepository loans,
    IAccountRepository accounts,
    ITransactionRepository transactions,
    LoanOptions options) : ILoanPayments
{
    // pega o empréstimo: cria a dívida e coloca o dinheiro na conta
    public async Task<LoanResponse?> TakeAsync(int loanId, LoanMoneyRequest request, CancellationToken ct = default)
    {
        // BUSCAR o empréstimo e a conta (a conta tem que ser do mesmo cliente)
        var loan = await loans.GetForUpdateAsync(loanId, ct);
        if (loan is null)
            return null;

        var account = await GetCustomerAccountAsync(request.AccountId, loan.CustomerId, ct);

        // FAZER: a dívida nasce com a taxa do configs.json; o dinheiro entra na conta
        loan.DebtTake(request.Amount, options.MonthlyRate);
        account.AmountAdd(request.Amount);

        // registra no extrato (Add não salva ainda)
        transactions.Add(new Transaction(account.Id, request.Amount,
            $"Empréstimo {loan.Id} recebido", TransactionType.Income, DateTime.UtcNow));

        // SALVAR: um save só grava o empréstimo, o saldo e a transação
        await loans.SaveChangesAsync(ct);
        return loan.ToResponse();
    }

    // paga a dívida (toda ou parte) com o dinheiro da conta
    public async Task<LoanResponse?> PayAsync(int loanId, LoanMoneyRequest request, CancellationToken ct = default)
    {
        var loan = await loans.GetForUpdateAsync(loanId, ct);
        if (loan is null)
            return null;

        var account = await GetCustomerAccountAsync(request.AccountId, loan.CustomerId, ct);

        // FAZER: abate a dívida (já com os juros pendentes) e tira o dinheiro da conta
        loan.DebtPay(request.Amount);
        account.AmountRemove(request.Amount); // se der erro aqui (sem saldo), nada é salvo

        transactions.Add(new Transaction(account.Id, request.Amount,
            $"Pagamento do empréstimo {loan.Id}", TransactionType.Expense, DateTime.UtcNow));

        await loans.SaveChangesAsync(ct);
        return loan.ToResponse();
    }

    // método auxiliar: a conta precisa existir e ser do mesmo cliente do empréstimo
    private async Task<Account> GetCustomerAccountAsync(int accountId, int customerId, CancellationToken ct)
    {
        var account = await accounts.GetForUpdateAsync(accountId, ct)
            ?? throw new ArgumentException($"A conta {accountId} não existe.");

        if (account.CustomerId != customerId)
            throw new InvalidOperationException($"A conta {accountId} não é desse cliente.");

        return account;
    }
}
