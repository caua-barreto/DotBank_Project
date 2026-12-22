using Banco.Application.Interfaces.Loans;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Loans;

// BLOQUEAR E DESBLOQUEAR um empréstimo.
// Ferramenta: loans, que busca e grava empréstimos no banco.
public class LoanBlocking(ILoanRepository loans) : ILoanBlocking
{
    // bloqueia o empréstimo: não permite novas dívidas
    public async Task<LoanResponse?> BlockAsync(int loanId, CancellationToken ct = default)
    {
        var loan = await loans.GetForUpdateAsync(loanId, ct);
        if (loan is null)
            return null;

        loan.LoanBlock();

        await loans.SaveChangesAsync(ct);
        return loan.ToResponse();
    }

    // desbloqueia o empréstimo (volta ao status que combina com a dívida)
    public async Task<LoanResponse?> UnblockAsync(int loanId, CancellationToken ct = default)
    {
        var loan = await loans.GetForUpdateAsync(loanId, ct);
        if (loan is null)
            return null;

        loan.LoanUnblock();

        await loans.SaveChangesAsync(ct);
        return loan.ToResponse();
    }
}
