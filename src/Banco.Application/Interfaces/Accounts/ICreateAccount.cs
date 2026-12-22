using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Accounts;

public interface ICreateAccount
{
    // abre uma conta nova para um cliente que já existe
    Task<AccountResponse> ExecuteAsync(CreateAccountRequest request, CancellationToken ct = default);
}
