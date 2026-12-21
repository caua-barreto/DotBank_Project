using Banco.Application.Interfaces;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services;

public class TransactionService(ITransactionRepository transactions, IAccountRepository accounts) : ITransactionService
{
    public async Task<IReadOnlyList<TransactionResponse>> ListAsync(CancellationToken ct = default) =>
        (await transactions.ListAsync(ct)).Select(t => t.ToResponse()).ToList();

    public async Task<TransactionResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await transactions.GetByIdAsync(id, ct))?.ToResponse();

    // extrato de uma conta
    public async Task<IReadOnlyList<TransactionResponse>> ListByAccountAsync(int accountId, CancellationToken ct = default) =>
        (await transactions.ListByAccountAsync(accountId, ct)).Select(t => t.ToResponse()).ToList();

    // lança uma receita (depósito, salário) ou despesa (saque, compra) e muda o saldo
    public async Task<TransactionResponse> CreateAsync(CreateTransactionRequest request, CancellationToken ct = default)
    {
        if (!Enum.TryParse<TransactionType>(request.Type, ignoreCase: true, out var type) || !Enum.IsDefined(type))
            throw new ArgumentException("Tipo inválido. Use Income ou Expense.");

        TransactionCategory? category = null; // categoria é opcional

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            if (!Enum.TryParse<TransactionCategory>(request.Category, ignoreCase: true, out var parsed)
                || !Enum.IsDefined(parsed))
                throw new ArgumentException("Categoria inválida.");

            category = parsed;
        }

        var account = await accounts.GetForUpdateAsync(request.AccountId, ct)
            ?? throw new ArgumentException($"A conta {request.AccountId} não existe.");

        var transaction = new Transaction(account.Id, request.Amount, request.Description,
            type, request.Date, category);

        if (transaction.Description.Length > 200)
            throw new ArgumentException("A descrição pode ter no máximo 200 caracteres.");

        if (type == TransactionType.Income)
            account.AmountAdd(request.Amount);
        else
            account.AmountRemove(request.Amount);

        // um save só: grava a transação e o saldo juntos
        await transactions.AddAsync(transaction, ct);
        return transaction.ToResponse();
    }
}
