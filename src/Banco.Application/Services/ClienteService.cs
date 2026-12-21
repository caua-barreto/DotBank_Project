using Banco.Application.Interfaces;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services;

public class CustomerService(ICustomerRepository repository) : ICustomerService
{
    public async Task<IReadOnlyList<CustomerResponse>> ListAsync(CancellationToken ct = default) =>
        (await repository.ListAsync(ct)).Select(c => c.ToResponse()).ToList();

    public async Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await repository.GetByIdAsync(id, ct))?.ToResponse();

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct = default)
    {
        if (!Enum.TryParse<Gender>(request.Gender, ignoreCase: true, out var gender))
            throw new ArgumentException("Gênero inválido. Use Male, Female ou Outros.");

        var customer = new Customer(request.FirstName, request.LastName, gender,
            request.Email, request.Cpf, request.CellNumber, request.BirthDate);

        // a entidade já deixou CPF e e-mail no formato que vai para o banco
        if (await repository.ExistsByCpfAsync(customer.Cpf, ct))
            throw new InvalidOperationException("Já existe um cliente com esse CPF.");

        if (await repository.ExistsByEmailAsync(customer.Email, ct: ct))
            throw new InvalidOperationException("Já existe um cliente com esse e-mail.");

        await repository.AddAsync(customer, ct);
        return customer.ToResponse();
    }

    public async Task<CustomerResponse?> ChangeEmailAsync(int id, string email, CancellationToken ct = default)
    {
        var customer = await repository.GetForUpdateAsync(id, ct);
        if (customer is null)
            return null;

        customer.EmailChange(email);

        if (await repository.ExistsByEmailAsync(customer.Email, id, ct))
            throw new InvalidOperationException("Já existe um cliente com esse e-mail.");

        await repository.SaveChangesAsync(ct);
        return customer.ToResponse();
    }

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
