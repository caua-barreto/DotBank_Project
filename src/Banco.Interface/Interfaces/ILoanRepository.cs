using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface ILoanRepository
{
    Task<IReadOnlyList<Loan>> ListAsync(CancellationToken ct = default);
    Task<Loan?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Loan loan, CancellationToken ct = default);
}
