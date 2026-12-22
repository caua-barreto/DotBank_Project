using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Transfers;

public interface ICreateTransfer
{
    // executa a transferência; sem saldo ou com conta inativa ela é gravada como Failed
    Task<TransferResponse> ExecuteAsync(CreateTransferRequest request, CancellationToken ct = default);
}
