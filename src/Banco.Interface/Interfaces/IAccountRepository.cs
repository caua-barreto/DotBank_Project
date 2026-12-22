using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface IAccountRepository
{
    Task<IReadOnlyList<Account>> ListAsync(CancellationToken ct = default);
    Task<Account?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Account account, CancellationToken ct = default);

    // busca com rastreamento, para alterar a conta (depositar, sacar...)
    Task<Account?> GetForUpdateAsync(int id, CancellationToken ct = default);

    // grava no banco as alterações feitas nos objetos rastreados
    Task SaveChangesAsync(CancellationToken ct = default);

    // já existe conta com esse número?
    Task<bool> ExistsByNumberAsync(string number, CancellationToken ct = default);

    // tudo de um cliente, ordenado por ID
    Task<IReadOnlyList<Account>> ListByCustomerAsync(int customerId, CancellationToken ct = default);
}
