using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces;

public interface ITransferService
{
    Task<IReadOnlyList<TransferResponse>> ListAsync(CancellationToken ct = default);
    Task<TransferResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TransferResponse> CreateAsync(CreateTransferRequest request, CancellationToken ct = default);
}
