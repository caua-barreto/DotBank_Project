using Banco.Application.Interfaces.Customers;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Customers;

// CADASTRAR CLIENTE.
// Ferramenta: repository, que busca e grava clientes no banco.
public class CreateCustomer(ICustomerRepository repository) : ICreateCustomer
{
    // cadastra um cliente novo
    public async Task<CustomerResponse> ExecuteAsync(CreateCustomerRequest request, CancellationToken ct = default)
    {
        // 1. CONFERIR: o gênero chega como texto e vira enum
        if (!Enum.TryParse<Gender>(request.Gender, ignoreCase: true, out var gender))
            throw new ArgumentException("Gênero inválido. Use Male, Female ou Outros.");

        // o construtor valida nome, e-mail, CPF, celular e idade
        var customer = new Customer(request.FirstName, request.LastName, gender,
            request.Email, request.Cpf, request.CellNumber, request.BirthDate);

        // a entidade já deixou CPF e e-mail no formato que vai para o banco
        // (só números / minúsculas), por isso a conferência vem depois de criá-la
        if (await repository.ExistsByCpfAsync(customer.Cpf, ct))
            throw new InvalidOperationException("Já existe um cliente com esse CPF.");

        if (await repository.ExistsByEmailAsync(customer.Email, ct: ct))
            throw new InvalidOperationException("Já existe um cliente com esse e-mail.");

        // 2. SALVAR e 3. DEVOLVER
        await repository.AddAsync(customer, ct);
        return customer.ToResponse();
    }
}
