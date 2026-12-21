using Banco.Application.Features.Investments;
using Banco.Application.Interfaces;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services;

public class TicketService(
    ITicketRepository tickets,
    ICustomerRepository customers,
    IAccountRepository accounts,
    ITransactionRepository transactions,
    TicketOptions options) : ITicketService
{
    public async Task<IReadOnlyList<TicketResponse>> ListAsync(CancellationToken ct = default) =>
        (await tickets.ListAsync(ct)).Select(t => t.ToResponse()).ToList();

    public async Task<TicketResponse?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await tickets.GetByIdAsync(id, ct))?.ToResponse();

    // primeira compra de um ativo
    public async Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken ct = default)
    {
        if (!Enum.TryParse<TicketType>(request.Type, ignoreCase: true, out var type) || !Enum.IsDefined(type))
            throw new ArgumentException("Tipo inválido. Use Cdb, Dollar ou Btc.");

        if (await customers.GetByIdAsync(request.CustomerId, ct) is null)
            throw new ArgumentException($"O cliente {request.CustomerId} não existe.");

        var account = await GetCustomerAccountAsync(request.AccountId, request.CustomerId, ct);
        var price = options.PriceOf(type); // o preço vem da configuração, não do cliente

        var ticket = new Ticket(request.CustomerId, type, request.Quantity, price);
        var total = Total(request.Quantity, price);

        account.AmountRemove(total);
        transactions.Add(new Transaction(account.Id, total,
            $"Compra de {type}", TransactionType.Expense, DateTime.UtcNow));

        // um save só: investimento, saldo e transação
        await tickets.AddAsync(ticket, ct);
        return ticket.ToResponse();
    }

    public async Task<TicketResponse?> BuyAsync(int ticketId, TicketTradeRequest request, CancellationToken ct = default)
    {
        var ticket = await tickets.GetForUpdateAsync(ticketId, ct);
        if (ticket is null)
            return null;

        var account = await GetCustomerAccountAsync(request.AccountId, ticket.CustomerId, ct);
        var price = options.PriceOf(ticket.Type);

        ticket.TicketBuy(request.Quantity, price);
        var total = Total(request.Quantity, price);

        account.AmountRemove(total);
        transactions.Add(new Transaction(account.Id, total,
            $"Compra de {ticket.Type}", TransactionType.Expense, DateTime.UtcNow));

        await tickets.SaveChangesAsync(ct);
        return ticket.ToResponse();
    }

    public async Task<TicketResponse?> SellAsync(int ticketId, TicketTradeRequest request, CancellationToken ct = default)
    {
        var ticket = await tickets.GetForUpdateAsync(ticketId, ct);
        if (ticket is null)
            return null;

        var account = await GetCustomerAccountAsync(request.AccountId, ticket.CustomerId, ct);
        var price = options.PriceOf(ticket.Type);

        ticket.TicketSell(request.Quantity, price);
        var total = Total(request.Quantity, price);

        account.AmountAdd(total);
        transactions.Add(new Transaction(account.Id, total,
            $"Venda de {ticket.Type}", TransactionType.Income, DateTime.UtcNow));

        await tickets.SaveChangesAsync(ct);
        return ticket.ToResponse();
    }

    // valor em dinheiro, com 2 casas
    private static decimal Total(decimal quantity, decimal price) =>
        Math.Round(quantity * price, 2);

    // a conta precisa existir e ser do mesmo cliente
    private async Task<Account> GetCustomerAccountAsync(int accountId, int customerId, CancellationToken ct)
    {
        var account = await accounts.GetForUpdateAsync(accountId, ct)
            ?? throw new ArgumentException($"A conta {accountId} não existe.");

        if (account.CustomerId != customerId)
            throw new InvalidOperationException($"A conta {accountId} não é desse cliente.");

        return account;
    }
}
