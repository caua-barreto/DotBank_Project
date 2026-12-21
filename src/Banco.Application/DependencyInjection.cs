using Banco.Application.Interfaces;
using Banco.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Banco.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<ITransferService, TransferService>();
        services.AddScoped<ILoanService, LoanService>();
        services.AddScoped<ITicketService, TicketService>();
        return services;
    }
}
