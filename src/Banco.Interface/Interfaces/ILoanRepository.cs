using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface ILoanRepository
{
    Task<IReadOnlyList<Loan>> ListAsync(CancellationToken ct = default);
    Task<Loan?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Loan loan, CancellationToken ct = default);

    // busca com rastreamento, para alterar
    Task<Loan?> GetForUpdateAsync(int id, CancellationToken ct = default);

    // grava no banco as alterações feitas nos objetos rastreados
    Task SaveChangesAsync(CancellationToken ct = default);

    // tudo de um cliente, ordenado por ID
    Task<IReadOnlyList<Loan>> ListByCustomerAsync(int customerId, CancellationToken ct = default);
}
