using Banco.Application.Interfaces.Customers;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Banco.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Clientes")]
public class CustomersController(
    ICustomerQueries queries,
    ICreateCustomer createCustomer,
    IUpdateCustomerContact updateContact) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lista todos os clientes")]
    [EndpointDescription("Devolve todos os clientes cadastrados, em ordem de nome.")]
    [ProducesResponseType<IReadOnlyList<CustomerResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> List(CancellationToken ct) =>
        Ok(await queries.ListAsync(ct));

    [HttpGet("{id:int}")]
    [EndpointSummary("Busca um cliente pelo ID")]
    [EndpointDescription("Devolve 404 se não existir cliente com esse ID.")]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetById(int id, CancellationToken ct)
    {
        var customer = await queries.GetByIdAsync(id, ct);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    [EndpointSummary("Cadastra um cliente novo")]
    [EndpointDescription("Valida nome, e-mail, CPF, celular e idade (mínimo 18 anos). Dado inválido devolve 400; CPF ou e-mail já cadastrado devolve 409.")]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Create(CreateCustomerRequest request, CancellationToken ct)
    {
        try
        {
            var customer = await createCustomer.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex) // CPF ou e-mail repetido
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPatch("{id:int}/email")]
    [EndpointSummary("Troca o e-mail de um cliente")]
    [EndpointDescription("O novo e-mail precisa ser válido e não pode ser de outro cliente (409).")]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> ChangeEmail(int id, ChangeEmailRequest request, CancellationToken ct)
    {
        try
        {
            var customer = await updateContact.ChangeEmailAsync(id, request.Email, ct);
            return customer is null ? NotFound() : Ok(customer);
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

    [HttpPatch("{id:int}/cell-number")]
    [EndpointSummary("Troca o celular de um cliente")]
    [EndpointDescription("O celular precisa ter 10 ou 11 dígitos, com DDD.")]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> ChangeCellNumber(int id, ChangeCellNumberRequest request, CancellationToken ct)
    {
        try
        {
            var customer = await updateContact.ChangeCellNumberAsync(id, request.CellNumber, ct);
            return customer is null ? NotFound() : Ok(customer);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
