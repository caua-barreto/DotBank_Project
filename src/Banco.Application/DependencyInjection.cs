using Banco.Application.Interfaces;
using Banco.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Banco.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        return services;
    }
}
