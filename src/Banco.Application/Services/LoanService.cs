using Banco.Application.Features.Loans;
using Banco.Application.Interfaces;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services;

public class LoanService(
    ILoanRepository loans,
    ICustomerRepository customers,
    IAccountRepository accounts,
    ITransactionRepository transactions,
    LoanOptions options) : ILoanService
{
    public async Task<IReadOnlyList<LoanResponse>> ListAsync(CancellationToken ct = default) =>
        (await loans.ListAsync(ct)).Select(l => l.ToResponse()).ToList();

    public async Task<LoanResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await loans.GetByIdAsync(id, ct))?.ToResponse();

    // só abre o limite, não movimenta dinheiro
    public async Task<LoanResponse> CreateAsync(CreateLoanRequest request, CancellationToken ct = default)
    {
        if (await customers.GetByIdAsync(request.CustomerId, ct) is null)
            throw new ArgumentException($"O cliente {request.CustomerId} não existe.");

        var loan = new Loan(request.CustomerId, request.CreditLimit);

        await loans.AddAsync(loan, ct);
        return loan.ToResponse();
    }

    // pega o empréstimo: cria a dívida e coloca o dinheiro na conta
    public async Task<LoanResponse?> TakeAsync(int loanId, LoanMoneyRequest request, CancellationToken ct = default)
    {
        var loan = await loans.GetForUpdateAsync(loanId, ct);
        if (loan is null)
            return null;

        var account = await GetCustomerAccountAsync(request.AccountId, loan.CustomerId, ct);

        loan.DebtTake(request.Amount, options.MonthlyRate);
        account.AmountAdd(request.Amount);
        transactions.Add(new Transaction(account.Id, request.Amount,
            $"Empréstimo {loan.Id} recebido", TransactionType.Income, DateTime.UtcNow));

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

        loan.DebtPay(request.Amount);
        account.AmountRemove(request.Amount); // se der erro aqui, nada é salvo
        transactions.Add(new Transaction(account.Id, request.Amount,
            $"Pagamento do empréstimo {loan.Id}", TransactionType.Expense, DateTime.UtcNow));

        await loans.SaveChangesAsync(ct);
        return loan.ToResponse();
    }

    public async Task<LoanResponse?> BlockAsync(int loanId, CancellationToken ct = default)
    {
        var loan = await loans.GetForUpdateAsync(loanId, ct);
        if (loan is null)
            return null;

        loan.LoanBlock();

        await loans.SaveChangesAsync(ct);
        return loan.ToResponse();
    }

    public async Task<LoanResponse?> UnblockAsync(int loanId, CancellationToken ct = default)
    {
        var loan = await loans.GetForUpdateAsync(loanId, ct);
        if (loan is null)
            return null;

        loan.LoanUnblock();

        await loans.SaveChangesAsync(ct);
        return loan.ToResponse();
    }

    // a conta precisa existir e ser do mesmo cliente
    private async Task<Account> GetCustomerAccountAsync(int accountId, int customerId, CancellationToken ct)
    {
        var account = await accounts.GetForUpdateAsync(accountId, ct)
            ?? throw new ArgumentException($"A conta {accountId} não existe.");

        if (account.CustomerId != customerId)
            throw new InvalidOperationException($"A conta {accountId} não é desse cliente.");

        return account;
    }
}
