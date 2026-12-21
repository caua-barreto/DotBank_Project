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

    // busca com rastreamento, para alterar
    Task<Customer?> GetForUpdateAsync(int id, CancellationToken ct = default);

    // grava no banco as alterações feitas nos objetos rastreados
    Task SaveChangesAsync(CancellationToken ct = default);

    Task<bool> ExistsByCpfAsync(string cpf, CancellationToken ct = default);

    // ignoreId: não conta o próprio cliente quando ele está trocando de e-mail
    Task<bool> ExistsByEmailAsync(string email, int ignoreId = 0, CancellationToken ct = default);
}
