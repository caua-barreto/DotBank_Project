using Banco.Application.Interfaces.Accounts;
using Banco.Application.Services.Accounts;
using Banco.Application.Interfaces.Customers;
using Banco.Application.Services.Customers;
using Banco.Application.Interfaces.Loans;
using Banco.Application.Services.Loans;
using Banco.Application.Interfaces.Tickets;
using Banco.Application.Services.Tickets;
using Banco.Application.Interfaces.Transactions;
using Banco.Application.Services.Transactions;
using Banco.Application.Interfaces.Transfers;
using Banco.Application.Services.Transfers;
using Microsoft.Extensions.DependencyInjection;

namespace Banco.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerQueries, CustomerQueries>();
        services.AddScoped<ICreateCustomer, CreateCustomer>();
        services.AddScoped<IUpdateCustomerContact, UpdateCustomerContact>();
        services.AddScoped<IAccountQueries, AccountQueries>();
        services.AddScoped<ICreateAccount, CreateAccount>();
        services.AddScoped<IChangeCreditLimit, ChangeCreditLimit>();
        services.AddScoped<ITransactionQueries, TransactionQueries>();
        services.AddScoped<ICreateTransaction, CreateTransaction>();
        services.AddScoped<ITransferQueries, TransferQueries>();
        services.AddScoped<ICreateTransfer, CreateTransfer>();
        services.AddScoped<ILoanQueries, LoanQueries>();
        services.AddScoped<ICreateLoan, CreateLoan>();
        services.AddScoped<ILoanPayments, LoanPayments>();
        services.AddScoped<ILoanBlocking, LoanBlocking>();
        services.AddScoped<ITicketQueries, TicketQueries>();
        services.AddScoped<ITicketTrades, TicketTrades>();
        return services;
    }
}
