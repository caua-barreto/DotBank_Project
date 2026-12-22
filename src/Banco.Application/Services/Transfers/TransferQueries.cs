using Banco.Application.Interfaces.Transfers;
using Banco.Application.Mappings;
using Banco.Dtos.Responses;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Transfers;

// CONSULTAS DE TRANSFERÊNCIA: só lê dados, não altera nada.
// Ferramenta: transfers, que busca transferências no banco.
public class TransferQueries(ITransferRepository transfers) : ITransferQueries
{
    // todas as transferências
    public async Task<IReadOnlyList<TransferResponse>> ListAsync(CancellationToken ct = default) =>
        (await transfers.ListAsync(ct)).Select(t => t.ToResponse()).ToList();

    // uma transferência pelo ID (null se não existir)
    public async Task<TransferResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await transfers.GetByIdAsync(id, ct))?.ToResponse();
}
