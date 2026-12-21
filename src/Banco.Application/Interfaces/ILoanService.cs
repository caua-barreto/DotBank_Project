using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces;

public interface ILoanService
{
    Task<IReadOnlyList<LoanResponse>> ListAsync(CancellationToken ct = default);
    Task<LoanResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<LoanResponse> CreateAsync(CreateLoanRequest request, CancellationToken ct = default);

    Task<LoanResponse?> TakeAsync(int loanId, LoanMoneyRequest request, CancellationToken ct = default);
    Task<LoanResponse?> PayAsync(int loanId, LoanMoneyRequest request, CancellationToken ct = default);
    Task<LoanResponse?> BlockAsync(int loanId, CancellationToken ct = default);
    Task<LoanResponse?> UnblockAsync(int loanId, CancellationToken ct = default);
}
