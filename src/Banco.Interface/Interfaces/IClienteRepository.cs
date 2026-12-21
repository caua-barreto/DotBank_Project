using Banco.Interface.Entities;

namespace Banco.Interface.Interfaces;

public interface ICustomerRepository
{

    // devolve todos os clientes
    Task<IReadOnlyList<Customer>> ListAsync(CancellationToken ct = default);

    //busca um cliente por ID
    Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default);

    // Adciona um cliente novo
    Task AddAsync(Customer cliente, CancellationToken ct = default);
}
