using Banco.Application.Interfaces.Loans;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Banco.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Empréstimos")]
public class LoansController(
    ILoanQueries queries,
    ICreateLoan createLoan,
    ILoanPayments payments,
    ILoanBlocking blocking) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista todos os empréstimos")]
    [EndpointDescription("Devolve os empréstimos com a dívida de hoje (CurrentDebt), já com os juros pendentes.")]
    [ProducesResponseType<IReadOnlyList<LoanResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LoanResponse>>> List(CancellationToken ct) =>
        Ok(await queries.ListAsync(ct));

    [HttpGet("{id:int}")]
    [EndpointSummary("Busca um empréstimo pelo ID")]
    [EndpointDescription("Devolve 404 se não existir empréstimo com esse ID.")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoanResponse>> GetById(int id, CancellationToken ct)
    {
        var loan = await queries.GetByIdAsync(id, ct);
        return loan is null ? NotFound() : Ok(loan);
    }

    [HttpGet("by-customer/{customerId:int}")]
    [EndpointSummary("Lista os empréstimos de um cliente")]
    [EndpointDescription("Devolve os empréstimos do cliente, em ordem de ID (lista vazia se ele não tiver nenhum). Devolve 404 se o cliente não existir.")]
    [ProducesResponseType<IReadOnlyList<LoanResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<LoanResponse>>> ListByCustomer(int customerId, CancellationToken ct)
    {
        var items = await queries.ListByCustomerAsync(customerId, ct);
        return items is null ? NotFound() : Ok(items);
    }

    [HttpPost]
    [EndpointSummary("Abre o limite de empréstimo de um cliente")]
    [EndpointDescription("Só define quanto o cliente pode pegar emprestado; não movimenta dinheiro. O limite é o padrão do banco (definido no configs.json). O empréstimo nasce Inactive, sem dívida. Para pegar o dinheiro, use /take.")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoanResponse>> Create(CreateLoanRequest request, CancellationToken ct)
    {
        try
        {
            var loan = await createLoan.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = loan.Id }, loan);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // pega dinheiro emprestado (o valor entra na conta informada)
    [HttpPost("{id:int}/take")]
    [EndpointSummary("Pega dinheiro emprestado")]
    [EndpointDescription("Cria a dívida, com os juros mensais da configuração, e coloca o valor na conta informada (que precisa ser do mesmo cliente), registrando uma entrada no extrato. Devolve 409 se o empréstimo está bloqueado, já tem dívida em aberto, o valor passa do limite ou a conta é de outro cliente.")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanResponse>> Take(int id, LoanMoneyRequest request, CancellationToken ct)
    {
        try
        {
            var loan = await payments.TakeAsync(id, request, ct);
            return loan is null ? NotFound() : Ok(loan);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    // paga a dívida (o valor sai da conta informada)
    [HttpPost("{id:int}/pay")]
    [EndpointSummary("Paga a dívida do empréstimo (total ou parte)")]
    [EndpointDescription("Primeiro cobra os juros pendentes, depois abate o valor e tira o dinheiro da conta informada, registrando uma saída no extrato. Devolve 409 se o valor passa da dívida, a conta não tem saldo ou é de outro cliente. Empréstimo bloqueado pode ser pago. Quitado, a dívida e os juros zeram.")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanResponse>> Pay(int id, LoanMoneyRequest request, CancellationToken ct)
    {
        try
        {
            var loan = await payments.PayAsync(id, request, ct);
            return loan is null ? NotFound() : Ok(loan);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPost("{id:int}/block")]
    [EndpointSummary("Bloqueia o empréstimo")]
    [EndpointDescription("Impede o cliente de pegar nova dívida. Os juros continuam acumulando e a dívida existente ainda pode ser paga.")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanResponse>> Block(int id, CancellationToken ct)
    {
        try
        {
            var loan = await blocking.BlockAsync(id, ct);
            return loan is null ? NotFound() : Ok(loan);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPost("{id:int}/unblock")]
    [EndpointSummary("Desbloqueia o empréstimo")]
    [EndpointDescription("Volta para Active se há dívida, ou Inactive se não há. Devolve 409 se o empréstimo não estava bloqueado.")]
    [ProducesResponseType<LoanResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanResponse>> Unblock(int id, CancellationToken ct)
    {
        try
        {
            var loan = await blocking.UnblockAsync(id, ct);
            return loan is null ? NotFound() : Ok(loan);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
