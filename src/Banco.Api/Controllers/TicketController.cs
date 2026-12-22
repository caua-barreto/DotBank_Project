using Banco.Application.Interfaces.Tickets;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Banco.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Investimentos")]
public class TicketsController(
    ITicketQueries queries,
    ITicketTrades trades) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista todos os investimentos")]
    [EndpointDescription("Devolve os investimentos com quantidade e valor (Balance = preço da unidade x quantidade).")]
    [ProducesResponseType<IReadOnlyList<TicketResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TicketResponse>>> List(CancellationToken ct) =>
        Ok(await queries.ListAsync(ct));

    [HttpGet("{id:int}")]
    [EndpointSummary("Busca um investimento pelo ID")]
    [EndpointDescription("Devolve 404 se não existir investimento com esse ID.")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketResponse>> GetById(int id, CancellationToken ct)
    {
        var ticket = await queries.GetByIdAsync(id, ct);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    // primeira compra de um ativo (o valor sai da conta informada)
    [HttpGet("by-customer/{customerId:int}")]
    [EndpointSummary("Lista os investimentos de um cliente")]
    [EndpointDescription("Devolve os investimentos do cliente, em ordem de ID (lista vazia se ele não tiver nenhum). Devolve 404 se o cliente não existir.")]
    [ProducesResponseType<IReadOnlyList<TicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<TicketResponse>>> ListByCustomer(int customerId, CancellationToken ct)
    {
        var items = await queries.ListByCustomerAsync(customerId, ct);
        return items is null ? NotFound() : Ok(items);
    }

    [HttpPost]
    [EndpointSummary("Faz a primeira compra de um investimento")]
    [EndpointDescription("Cria o investimento e tira da conta informada (do mesmo cliente) o valor quantidade x preço do ativo. O preço vem da configuração do banco, não do pedido. Registra uma saída no extrato. Sem saldo, ou conta de outro cliente, devolve 409.")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketResponse>> Create(CreateTicketRequest request, CancellationToken ct)
    {
        try
        {
            var ticket = await trades.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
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

    [HttpPost("{id:int}/buy")]
    [EndpointSummary("Compra mais unidades de um investimento")]
    [EndpointDescription("Soma a quantidade e tira o valor da conta informada, ao preço atual do ativo. Sem saldo, ou conta de outro cliente, devolve 409.")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketResponse>> Buy(int id, TicketTradeRequest request, CancellationToken ct)
    {
        try
        {
            var ticket = await trades.BuyAsync(id, request, ct);
            return ticket is null ? NotFound() : Ok(ticket);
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

    [HttpPost("{id:int}/sell")]
    [EndpointSummary("Vende unidades de um investimento")]
    [EndpointDescription("Diminui a quantidade e coloca o valor na conta informada, ao preço atual do ativo. Vender mais do que o cliente tem, ou usar conta de outro cliente, devolve 409.")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketResponse>> Sell(int id, TicketTradeRequest request, CancellationToken ct)
    {
        try
        {
            var ticket = await trades.SellAsync(id, request, ct);
            return ticket is null ? NotFound() : Ok(ticket);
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
}
