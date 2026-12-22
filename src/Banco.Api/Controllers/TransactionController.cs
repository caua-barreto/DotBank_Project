using Banco.Application.Interfaces.Transactions;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Banco.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Transações")]
public class TransactionsController(
    ITransactionQueries queries,
    ICreateTransaction createTransaction) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista todas as transações")]
    [EndpointDescription("Devolve as transações de todas as contas, da mais nova para a mais antiga. Para o extrato de uma conta, use by-account.")]
    [ProducesResponseType<IReadOnlyList<TransactionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> List(CancellationToken ct) =>
        Ok(await queries.ListAsync(ct));

    [HttpGet("{id:int}")]
    [EndpointSummary("Busca uma transação pelo ID")]
    [EndpointDescription("Devolve 404 se não existir transação com esse ID.")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionResponse>> GetById(int id, CancellationToken ct)
    {
        var transaction = await queries.GetByIdAsync(id, ct);
        return transaction is null ? NotFound() : Ok(transaction);
    }

    [HttpGet("by-account/{accountId:int}")]
    [EndpointSummary("Extrato de uma conta")]
    [EndpointDescription("Devolve só as transações da conta, da mais nova para a mais antiga. Conta sem movimentação, ou inexistente, devolve lista vazia.")]
    [ProducesResponseType<IReadOnlyList<TransactionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> ListByAccount(int accountId, CancellationToken ct) =>
        Ok(await queries.ListByAccountAsync(accountId, ct));

    [HttpPost]
    [EndpointSummary("Lança uma transação e muda o saldo da conta")]
    [EndpointDescription("Income soma no saldo (depósito, salário); Expense subtrai (saque, compra). Uma despesa acima do saldo mais o limite de crédito, ou em conta inativa, devolve 409 e não grava nada. Conta inexistente, tipo ou categoria inválidos devolvem 400.")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransactionResponse>> Create(CreateTransactionRequest request, CancellationToken ct)
    {
        try
        {
            var transaction = await createTransaction.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex) // sem saldo ou conta inativa
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
