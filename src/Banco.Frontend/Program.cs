using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Banco.Frontend;
using Banco.Frontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl não configurada em wwwroot/appsettings.json.");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
// um ApiClient por assunto; todos usam o HttpClient acima
builder.Services.AddScoped<CustomerApiClient>();
builder.Services.AddScoped<AccountApiClient>();
builder.Services.AddScoped<TransactionApiClient>();
builder.Services.AddScoped<TransferApiClient>();
builder.Services.AddScoped<LoanApiClient>();
builder.Services.AddScoped<TicketApiClient>();

await builder.Build().RunAsync();
