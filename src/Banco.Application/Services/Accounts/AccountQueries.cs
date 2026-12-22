using Banco.Application.Interfaces.Accounts;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Accounts;

// CONSULTAS DE CONTA: só lê dados, não altera nada.
// Ferramenta: accounts, que busca contas no banco.
public class AccountQueries(IAccountRepository accounts) : IAccountQueries
{
    // devolve todas as contas
    // ListAsync (repositório) -> lista de Account; Select converte cada uma em AccountResponse (o JSON que sai)
    public async Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken ct = default) =>
        (await accounts.ListAsync(ct)).Select(a => a.ToResponse()).ToList();

    // busca uma conta por ID (null se não existir)
    // o "?." só converte se achou algo; se veio null, continua null (o controller responde 404)
    public async Task<AccountResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await accounts.GetByIdAsync(id, ct))?.ToResponse();
}
