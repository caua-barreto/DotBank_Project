using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Loans;

public interface ILoanQueries
{
    // todos os empréstimos
    Task<IReadOnlyList<LoanResponse>> ListAsync(CancellationToken ct = default);

    // um empréstimo pelo ID (null se não existir)
    Task<LoanResponse?> GetByIdAsync(int id, CancellationToken ct = default);
}
