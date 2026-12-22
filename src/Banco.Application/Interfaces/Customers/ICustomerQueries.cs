using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Customers;

public interface ICustomerQueries
{
    // devolve todos os clientes (cada Customer vira um CustomerResponse)
    Task<IReadOnlyList<CustomerResponse>> ListAsync(CancellationToken ct = default);

    // busca por ID; null se não existir (o controller responde 404)
    Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken ct = default);
}
