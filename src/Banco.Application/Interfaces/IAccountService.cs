using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces;

public interface IAccountService
{
    Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken ct = default);
    Task<AccountResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<AccountResponse> CreateAsync(CreateAccountRequest request, CancellationToken ct = default);

    Task<AccountResponse?> ChangeCreditLimitAsync(int id, decimal newLimit, CancellationToken ct = default);
}
