using Banco.Application.Interfaces;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services;

public class TransferService(
    ITransferRepository transfers,
    IAccountRepository accounts,
    ITransactionRepository transactions) : ITransferService
{
    public async Task<IReadOnlyList<TransferResponse>> ListAsync(CancellationToken ct = default) =>
        (await transfers.ListAsync(ct)).Select(t => t.ToResponse()).ToList();

    public async Task<TransferResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await transfers.GetByIdAsync(id, ct))?.ToResponse();

    // executa a transferência; sem saldo ou com conta inativa ela é gravada como Failed
    public async Task<TransferResponse> CreateAsync(CreateTransferRequest request, CancellationToken ct = default)
    {
        // o construtor já recusa mesma conta e valor <= 0
        var transfer = new Transfer(request.FromAccountId, request.ToAccountId,
            request.Amount, request.Description);

        if (transfer.Description?.Length > 200)
            throw new ArgumentException("A descrição pode ter no máximo 200 caracteres.");

        var from = await accounts.GetForUpdateAsync(request.FromAccountId, ct)
            ?? throw new ArgumentException($"A conta de origem {request.FromAccountId} não existe.");

        var to = await accounts.GetForUpdateAsync(request.ToAccountId, ct)
            ?? throw new ArgumentException($"A conta de destino {request.ToAccountId} não existe.");

        // o destino é conferido ANTES de tirar da origem, para nunca gravar só o débito
        if (to.Status != AccountStatus.Online)
        {
            transfer.TransferFail($"A conta de destino não está ativa (status: {to.Status}).");
        }
        else
        {
            try
            {
                from.AmountRemove(transfer.Amount);
                to.AmountAdd(transfer.Amount);

                var now = DateTime.UtcNow;
                transactions.Add(new Transaction(from.Id, transfer.Amount,
                    $"Transferência para a conta {to.Number}", TransactionType.Expense, now));
                transactions.Add(new Transaction(to.Id, transfer.Amount,
                    $"Transferência da conta {from.Number}", TransactionType.Income, now));

                transfer.TransferComplete();
            }
            catch (InvalidOperationException ex) // origem sem saldo ou inativa
            {
                transfer.TransferFail(ex.Message);
            }
        }

        // um save só: transferência, saldos e as duas transações
        await transfers.AddAsync(transfer, ct);
        return transfer.ToResponse();
    }
}
