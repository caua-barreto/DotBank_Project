using Banco.Dtos.Requests;
using Banco.Dtos.Responses;

namespace Banco.Application.Interfaces.Transactions;

public interface ICreateTransaction
{
    // lança uma receita (depósito, salário) ou despesa (saque, compra) e muda o saldo
    Task<TransactionResponse> ExecuteAsync(CreateTransactionRequest request, CancellationToken ct = default);
}
