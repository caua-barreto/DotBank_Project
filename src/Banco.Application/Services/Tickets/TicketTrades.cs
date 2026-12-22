using Banco.Application.Features.Investments;
using Banco.Application.Interfaces.Tickets;
using Banco.Application.Mappings;
using Banco.Dtos.Requests;
using Banco.Dtos.Responses;
using Banco.Interface.Entities;
using Banco.Interface.Enums;
using Banco.Interface.Interfaces;

namespace Banco.Application.Services.Tickets;

// COMPRAR E VENDER INVESTIMENTOS (Ticket): CDB, dólar e bitcoin.
// Ferramentas:
//   tickets      -> busca e grava investimentos
//   customers    -> confere se o cliente existe
//   accounts     -> a conta que paga a compra ou recebe a venda
//   transactions -> registra no extrato
//   options      -> o preço de cada ativo, lido do configs.json (não vem do cliente)
public class TicketTrades(
    ITicketRepository tickets,
    ICustomerRepository customers,
    IAccountRepository accounts,
    ITransactionRepository transactions,
    TicketOptions options) : ITicketTrades
{
    // primeira compra de um ativo
    public async Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken ct = default)
    {
        // 1. CONFERIR: tipo (texto -> enum), cliente e conta
        if (!Enum.TryParse<TicketType>(request.Type, ignoreCase: true, out var type) || !Enum.IsDefined(type))
            throw new ArgumentException("Tipo inválido. Use Cdb, Dollar ou Btc.");

        if (await customers.GetByIdAsync(request.CustomerId, ct) is null)
            throw new ArgumentException($"O cliente {request.CustomerId} não existe.");

        var account = await GetCustomerAccountAsync(request.AccountId, request.CustomerId, ct);
        var price = options.PriceOf(type); // o preço vem da configuração, não do cliente

        // 2. FAZER: cria o investimento e tira o valor da compra da conta
        var ticket = new Ticket(request.CustomerId, type, request.Quantity, price);
        var total = Total(request.Quantity, price);

        account.AmountRemove(total);
        transactions.Add(new Transaction(account.Id, total,
            $"Compra de {type}", TransactionType.Expense, DateTime.UtcNow));

        // 3. SALVAR: um save só grava o investimento, o saldo e a transação
        await tickets.AddAsync(ticket, ct);
        return ticket.ToResponse();
    }

    // compra mais unidades de um investimento que já existe
    public async Task<TicketResponse?> BuyAsync(int ticketId, TicketTradeRequest request, CancellationToken ct = default)
    {
        var ticket = await tickets.GetForUpdateAsync(ticketId, ct);
        if (ticket is null)
            return null;

        var account = await GetCustomerAccountAsync(request.AccountId, ticket.CustomerId, ct);
        var price = options.PriceOf(ticket.Type);

        // a entidade soma a quantidade; o dinheiro sai da conta
        ticket.TicketBuy(request.Quantity, price);
        var total = Total(request.Quantity, price);

        account.AmountRemove(total);
        transactions.Add(new Transaction(account.Id, total,
            $"Compra de {ticket.Type}", TransactionType.Expense, DateTime.UtcNow));

        await tickets.SaveChangesAsync(ct);
        return ticket.ToResponse();
    }

    // vende unidades: a quantidade diminui e o dinheiro entra na conta
    public async Task<TicketResponse?> SellAsync(int ticketId, TicketTradeRequest request, CancellationToken ct = default)
    {
        var ticket = await tickets.GetForUpdateAsync(ticketId, ct);
        if (ticket is null)
            return null;

        var account = await GetCustomerAccountAsync(request.AccountId, ticket.CustomerId, ct);
        var price = options.PriceOf(ticket.Type);

        // a entidade recusa vender mais do que o cliente tem
        ticket.TicketSell(request.Quantity, price);
        var total = Total(request.Quantity, price);

        account.AmountAdd(total);
        transactions.Add(new Transaction(account.Id, total,
            $"Venda de {ticket.Type}", TransactionType.Income, DateTime.UtcNow));

        await tickets.SaveChangesAsync(ct);
        return ticket.ToResponse();
    }

    // valor em dinheiro da operação (quantidade x preço), com 2 casas
    private static decimal Total(decimal quantity, decimal price) =>
        Math.Round(quantity * price, 2, MidpointRounding.AwayFromZero);

    // método auxiliar: a conta precisa existir e ser do mesmo cliente do investimento
    private async Task<Account> GetCustomerAccountAsync(int accountId, int customerId, CancellationToken ct)
    {
        var account = await accounts.GetForUpdateAsync(accountId, ct)
            ?? throw new ArgumentException($"A conta {accountId} não existe.");

        if (account.CustomerId != customerId)
            throw new InvalidOperationException($"A conta {accountId} não é desse cliente.");

        return account;
    }
}
