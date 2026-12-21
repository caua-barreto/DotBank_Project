using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces;

public interface ILoanService
{
    Task<IReadOnlyList<LoanResponse>> ListAsync(CancellationToken ct = default);
    Task<LoanResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<LoanResponse> CreateAsync(CreateLoanRequest request, CancellationToken ct = default);
}
