using Banco.Application.Interfaces.Accounts;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Banco.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Contas")]
public class AccountsController(
    IAccountQueries queries,
    ICreateAccount createAccount,
    IChangeCreditLimit changeCreditLimit) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista todas as contas")]
    [EndpointDescription("Devolve todas as contas, com saldo e limite atuais.")]
    [ProducesResponseType<IReadOnlyList<AccountResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AccountResponse>>> List(CancellationToken ct) =>
        Ok(await queries.ListAsync(ct));

    [HttpGet("{id:int}")]
    [EndpointSummary("Busca uma conta pelo ID")]
    [EndpointDescription("Devolve 404 se não existir conta com esse ID.")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> GetById(int id, CancellationToken ct)
    {
        var account = await queries.GetByIdAsync(id, ct);
        return account is null ? NotFound() : Ok(account);
    }

    [HttpGet("by-customer/{customerId:int}")]
    [EndpointSummary("Lista as contas de um cliente")]
    [EndpointDescription("Devolve as contas do cliente, em ordem de ID (lista vazia se ele não tiver nenhum). Devolve 404 se o cliente não existir.")]
    [ProducesResponseType<IReadOnlyList<AccountResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AccountResponse>>> ListByCustomer(int customerId, CancellationToken ct)
    {
        var items = await queries.ListByCustomerAsync(customerId, ct);
        return items is null ? NotFound() : Ok(items);
    }

    [HttpPost]
    [EndpointSummary("Abre uma conta nova")]
    [EndpointDescription("A conta nasce ativa (Online), com saldo zero e com o limite de crédito padrão do banco (definido no configs.json, hoje 200). O cliente precisa existir (400) e o número da conta não pode repetir (409). Para pôr dinheiro nela, lance uma transação do tipo Income.")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> Create(CreateAccountRequest request, CancellationToken ct)
    {
        try
        {
            var account = await createAccount.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex) // número de conta repetido
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:int}/credit-limit")]
    [EndpointSummary("Muda o limite de crédito de uma conta")]
    [EndpointDescription("A conta precisa estar ativa. Se o saldo está negativo, o novo limite não pode ser menor do que o valor já usado (409).")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> ChangeCreditLimit(int id, ChangeCreditLimitRequest request, CancellationToken ct)
    {
        try
        {
            var account = await changeCreditLimit.ExecuteAsync(id, request.CreditLimit, ct);
            return account is null ? NotFound() : Ok(account);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex) // conta inativa ou limite menor que o já usado
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
