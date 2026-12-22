using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Accounts;

public interface IChangeCreditLimit
{
    // muda o limite de crédito (null se a conta não existir)
    Task<AccountResponse?> ExecuteAsync(int id, decimal newLimit, CancellationToken ct = default);
}
