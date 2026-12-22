using Banco.Application.Interfaces.Transfers;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Banco.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Transferências")]
public class TransfersController(
    ITransferQueries queries,
    ICreateTransfer createTransfer) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista todas as transferências")]
    [EndpointDescription("Devolve as transferências, inclusive as que falharam.")]
    [ProducesResponseType<IReadOnlyList<TransferResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransferResponse>>> List(CancellationToken ct) =>
        Ok(await queries.ListAsync(ct));

    [HttpGet("{id:int}")]
    [EndpointSummary("Busca uma transferência pelo ID")]
    [EndpointDescription("Devolve 404 se não existir transferência com esse ID.")]
    [ProducesResponseType<TransferResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransferResponse>> GetById(int id, CancellationToken ct)
    {
        var transfer = await queries.GetByIdAsync(id, ct);
        return transfer is null ? NotFound() : Ok(transfer);
    }

    // sem saldo ou com destino inativo NÃO é erro: a transferência é gravada com status "Failed"
    [HttpPost]
    [EndpointSummary("Transfere dinheiro de uma conta para outra")]
    [EndpointDescription("Tira da origem e põe no destino, e registra a saída e a entrada no extrato das duas contas, tudo de uma vez. Sem saldo, ou com conta inativa, NÃO devolve erro: responde 201 com Status Failed e o motivo em FailureReason, e nenhum saldo muda. Contas inexistentes, mesma conta nos dois lados ou valor inválido devolvem 400.")]
    [ProducesResponseType<TransferResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransferResponse>> Create(CreateTransferRequest request, CancellationToken ct)
    {
        try
        {
            var transfer = await createTransfer.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = transfer.Id }, transfer);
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
