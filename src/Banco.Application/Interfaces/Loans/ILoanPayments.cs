using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Loans;

public interface ILoanPayments
{
    // pega o empréstimo: cria a dívida e coloca o dinheiro na conta
    Task<LoanResponse?> TakeAsync(int loanId, LoanMoneyRequest request, CancellationToken ct = default);

    // paga a dívida (toda ou parte) com o dinheiro da conta
    Task<LoanResponse?> PayAsync(int loanId, LoanMoneyRequest request, CancellationToken ct = default);
}
