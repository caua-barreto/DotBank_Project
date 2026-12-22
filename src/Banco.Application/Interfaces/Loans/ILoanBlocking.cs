using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Loans;

public interface ILoanBlocking
{
    // bloqueia o empréstimo: não permite novas dívidas
    Task<LoanResponse?> BlockAsync(int loanId, CancellationToken ct = default);

    // desbloqueia o empréstimo (volta ao status que combina com a dívida)
    Task<LoanResponse?> UnblockAsync(int loanId, CancellationToken ct = default);
}
