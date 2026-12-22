using Banco.Application.Interfaces.Transactions;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Transactions;

// LANÇAR UMA TRANSAÇÃO: receita (depósito, salário) ou despesa (saque, compra).
// Lançar uma transação TAMBÉM muda o saldo da conta, por isso ele usa os dois repositórios.
public class CreateTransaction(ITransactionRepository transactions, IAccountRepository accounts) : ICreateTransaction
{
    // lança uma receita (depósito, salário) ou despesa (saque, compra) e muda o saldo
    public async Task<TransactionResponse> ExecuteAsync(CreateTransactionRequest request, CancellationToken ct = default)
    {
        // 1. CONFERIR: tipo e categoria chegam como texto e viram enum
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

        // 2. BUSCAR a conta com rastreamento (o saldo dela vai mudar)
        // "?? throw": se vier null (não achou), dá erro
        var account = await accounts.GetForUpdateAsync(request.AccountId, ct)
            ?? throw new ArgumentException($"A conta {request.AccountId} não existe.");

        // o construtor valida valor, descrição, tipo e categoria
        var transaction = new Transaction(account.Id, request.Amount, request.Description,
            type, request.Date, category);

        if (transaction.Description.Length > 200)
            throw new ArgumentException("A descrição pode ter no máximo 200 caracteres.");

        // 3. FAZER: receita soma no saldo; despesa subtrai (a Account recusa se não houver saldo)
        if (type == TransactionType.Income)
            account.AmountAdd(request.Amount);
        else
            account.AmountRemove(request.Amount);

        // 4. SALVAR: um save só grava a transação e o novo saldo juntos
        await transactions.AddAsync(transaction, ct);
        return transaction.ToResponse();
    }
}
