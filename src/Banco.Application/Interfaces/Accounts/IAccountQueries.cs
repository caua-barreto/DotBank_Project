using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Accounts;

public interface IAccountQueries
{
    // devolve todas as contas
    // ListAsync (repositório) -> lista de Account; Select converte cada uma em AccountResponse (o JSON que sai)
    Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken ct = default);

    // busca uma conta por ID (null se não existir)
    // o "?." só converte se achou algo; se veio null, continua null (o controller responde 404)
    Task<AccountResponse?> GetByIdAsync(int id, CancellationToken ct = default);

    // contas de um cliente (null se o cliente não existir: o controller responde 404)
    Task<IReadOnlyList<AccountResponse>?> ListByCustomerAsync(int customerId, CancellationToken ct = default);
}
