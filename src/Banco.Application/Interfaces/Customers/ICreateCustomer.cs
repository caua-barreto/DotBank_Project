using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Customers;

public interface ICreateCustomer
{
    // cadastra um cliente novo
    Task<CustomerResponse> ExecuteAsync(CreateCustomerRequest request, CancellationToken ct = default);
}
