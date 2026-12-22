using Banco.Application.Interfaces.Customers;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Customers;

// CONSULTAS DE CLIENTE: só lê dados, não altera nada.
// Ferramenta: repository, que busca clientes no banco.
public class CustomerQueries(ICustomerRepository repository) : ICustomerQueries
{
    // devolve todos os clientes (cada Customer vira um CustomerResponse)
    public async Task<IReadOnlyList<CustomerResponse>> ListAsync(CancellationToken ct = default) =>
        (await repository.ListAsync(ct)).Select(c => c.ToResponse()).ToList();

    // busca por ID; null se não existir (o controller responde 404)
    public async Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await repository.GetByIdAsync(id, ct))?.ToResponse();
}
