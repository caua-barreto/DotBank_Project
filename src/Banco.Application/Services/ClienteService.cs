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
            throw new ArgumentException("Gênero inválido. Use Male, Female ou Other.");

        var customer = new Customer(request.FirstName, request.LastName, gender,
            request.Email, request.Cpf, request.CellNumber, request.BirthDate);

        await repository.AddAsync(customer, ct);
        return customer.ToResponse();
    }
}