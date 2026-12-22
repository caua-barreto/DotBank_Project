using Banco.Application;
using Banco.Application.Features.Accounts;
using Banco.Application.Features.Investments;
using Banco.Application.Features.Loans;
using Banco.Application.Features.Saving;
using Banco.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// fatores que não são expostos pela API (Selic, TR, dias úteis)
builder.Configuration.AddJsonFile("configs.json", optional: false, reloadOnChange: false);
builder.Services.AddSingleton(
    builder.Configuration.GetSection("Savings").Get<SavingsOptions>()
    ?? throw new InvalidOperationException("Seção Savings não encontrada no configs.json."));

builder.Services.AddSingleton(
    builder.Configuration.GetSection("Account").Get<AccountOptions>()
    ?? throw new InvalidOperationException("Seção Account não encontrada no configs.json."));
builder.Services.AddSingleton(
    builder.Configuration.GetSection("Loan").Get<LoanOptions>()
    ?? throw new InvalidOperationException("Seção Loan não encontrada no configs.json."));
builder.Services.AddSingleton(
    builder.Configuration.GetSection("Ticket").Get<TicketOptions>()
    ?? throw new InvalidOperationException("Seção Ticket não encontrada no configs.json."));

const string BlazorCors = "BlazorWeb";

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "DOT Bank API";
        document.Info.Version = "v1";
        document.Info.Description =
            "API de um sistema bancário de estudo: clientes, contas, transações, transferências, " +
            "empréstimos e investimentos. Não há login: qualquer chamada vale para qualquer conta. " +
            "Os juros do empréstimo, os preços dos ativos e os fatores da poupança vêm do configs.json " +
            "e são valores fictícios. Dinheiro em reais; datas em UTC.";
        return Task.CompletedTask;
    }));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy(BlazorCors, policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "DOT Bank API";
        options.SwaggerEndpoint("/openapi/v1.json", "DOT Bank API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors(BlazorCors);
app.UseAuthorization();
app.MapControllers();

app.Run();
