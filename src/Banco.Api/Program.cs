using Banco.Application;
using Banco.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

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
