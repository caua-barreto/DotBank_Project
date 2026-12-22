using Banco.Application.Interfaces.Transfers;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Transfers;

// TRANSFERIR: tira dinheiro de uma conta e põe em outra.
// Ferramentas:
//   transfers    -> grava a transferência
//   accounts     -> busca as duas contas
//   transactions -> registra a saída e a entrada no extrato
public class CreateTransfer(
    ITransferRepository transfers,
    IAccountRepository accounts,
    ITransactionRepository transactions) : ICreateTransfer
{
    // executa a transferência; sem saldo ou com conta inativa ela é gravada como Failed
    public async Task<TransferResponse> ExecuteAsync(CreateTransferRequest request, CancellationToken ct = default)
    {
        // 1. CONFERIR: o construtor já recusa mesma conta e valor <= 0
        // (a transferência nasce com status Pending, "em andamento")
        var transfer = new Transfer(request.FromAccountId, request.ToAccountId,
            request.Amount, request.Description);

        if (transfer.Description?.Length > 200)
            throw new ArgumentException("A descrição pode ter no máximo 200 caracteres.");

        // 2. BUSCAR as duas contas (com rastreamento: os saldos vão mudar)
        // se alguma não existir, dá erro e nada é gravado
        var from = await accounts.GetForUpdateAsync(request.FromAccountId, ct)
            ?? throw new ArgumentException($"A conta de origem {request.FromAccountId} não existe.");

        var to = await accounts.GetForUpdateAsync(request.ToAccountId, ct)
            ?? throw new ArgumentException($"A conta de destino {request.ToAccountId} não existe.");

        // o destino é conferido ANTES de tirar da origem, para nunca gravar só o débito
        if (to.Status != AccountStatus.Online)
        {
            // não é erro da API: a transferência é gravada como Failed, com o motivo
            transfer.TransferFail($"A conta de destino não está ativa (status: {to.Status}).");
        }
        else
        {
            try
            {
                // 3. FAZER: tira da origem e põe no destino (as regras de saldo ficam na Account)
                from.AmountRemove(transfer.Amount);
                to.AmountAdd(transfer.Amount);

                // registra a saída e a entrada no extrato das duas contas
                // Add não salva ainda: o salvamento é um só, no fim
                var now = DateTime.UtcNow;
                transactions.Add(new Transaction(from.Id, transfer.Amount,
                    $"Transferência para a conta {to.Number}", TransactionType.Expense, now));
                transactions.Add(new Transaction(to.Id, transfer.Amount,
                    $"Transferência da conta {from.Number}", TransactionType.Income, now));

                transfer.TransferComplete(); // Pending -> Completed
            }
            catch (InvalidOperationException ex) // origem sem saldo ou inativa
            {
                // grava como Failed com o motivo (o saldo da origem não foi alterado)
                transfer.TransferFail(ex.Message);
            }
        }

        // 4. SALVAR: um save só grava a transferência, os dois saldos e as duas transações.
        // Ou grava tudo, ou nada: o dinheiro nunca sai de uma conta sem entrar na outra
        await transfers.AddAsync(transfer, ct);
        return transfer.ToResponse();
    }
}
