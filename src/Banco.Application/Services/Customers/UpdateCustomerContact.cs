using Banco.Application.Interfaces.Customers;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Customers;

// ALTERAR O CONTATO DO CLIENTE: e-mail e celular.
// Ferramenta: repository, que busca e grava clientes no banco.
public class UpdateCustomerContact(ICustomerRepository repository) : IUpdateCustomerContact
{
    // troca o e-mail de um cliente que já existe
    public async Task<CustomerResponse?> ChangeEmailAsync(int id, string email, CancellationToken ct = default)
    {
        // BUSCAR com rastreamento (para poder alterar)
        var customer = await repository.GetForUpdateAsync(id, ct);
        if (customer is null)
            return null;

        // FAZER: a entidade valida e troca o e-mail (só na memória por enquanto)
        customer.EmailChange(email);

        // o id é passado para não contar o próprio cliente como "e-mail repetido"
        if (await repository.ExistsByEmailAsync(customer.Email, id, ct))
            throw new InvalidOperationException("Já existe um cliente com esse e-mail.");

        // SALVAR: se deu erro acima, nada foi gravado
        await repository.SaveChangesAsync(ct);
        return customer.ToResponse();
    }

    // troca o celular de um cliente que já existe (mesmos passos: buscar, fazer, salvar)
    public async Task<CustomerResponse?> ChangeCellNumberAsync(int id, string cellNumber, CancellationToken ct = default)
    {
        var customer = await repository.GetForUpdateAsync(id, ct);
        if (customer is null)
            return null;

        customer.CellnumChange(cellNumber);

        await repository.SaveChangesAsync(ct);
        return customer.ToResponse();
    }
}
