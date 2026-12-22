using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Customers;

public interface IUpdateCustomerContact
{
    // troca o e-mail de um cliente que já existe
    Task<CustomerResponse?> ChangeEmailAsync(int id, string email, CancellationToken ct = default);

    // troca o celular de um cliente que já existe (mesmos passos: buscar, fazer, salvar)
    Task<CustomerResponse?> ChangeCellNumberAsync(int id, string cellNumber, CancellationToken ct = default);
}
