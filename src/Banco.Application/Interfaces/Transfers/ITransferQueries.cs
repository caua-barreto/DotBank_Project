using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Transfers;

public interface ITransferQueries
{
    // todas as transferências
    Task<IReadOnlyList<TransferResponse>> ListAsync(CancellationToken ct = default);

    // uma transferência pelo ID (null se não existir)
    Task<TransferResponse?> GetByIdAsync(int id, CancellationToken ct = default);
}
