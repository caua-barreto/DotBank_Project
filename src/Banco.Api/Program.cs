using Banco.Application;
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
    builder.Configuration.GetSection("Loan").Get<LoanOptions>()
    ?? throw new InvalidOperationException("Seção Loan não encontrada no configs.json."));
builder.Services.AddSingleton(
    builder.Configuration.GetSection("Ticket").Get<TicketOptions>()
    ?? throw new InvalidOperationException("Seção Ticket não encontrada no configs.json."));

const string BlazorCors = "BlazorWeb";

builder.Services.AddControllers();
builder.Services.AddOpenApi();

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
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Banco API v1"));
}

app.UseHttpsRedirection();
app.UseCors(BlazorCors);
app.UseAuthorization();
app.MapControllers();

app.Run();
