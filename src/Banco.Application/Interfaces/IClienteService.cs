using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerResponse>> ListAsync(CancellationToken ct = default);
    Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct = default);

    Task<CustomerResponse?> ChangeEmailAsync(int id, string email, CancellationToken ct = default);
    Task<CustomerResponse?> ChangeCellNumberAsync(int id, string cellNumber, CancellationToken ct = default);
}
