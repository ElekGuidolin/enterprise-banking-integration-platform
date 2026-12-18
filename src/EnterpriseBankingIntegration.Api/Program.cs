using EnterpriseBankingIntegration.Infrastructure;
using EnterpriseBankingIntegration.Application.CreditApplications.Commands;
using EnterpriseBankingIntegration.Application.CreditApplications.Queries;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString =
    builder.Configuration.GetConnectionString(
        "BankingDatabase")
    ?? throw new InvalidOperationException(
        "BankingDatabase connection string is not configured.");

builder.Services.AddInfrastructure(connectionString);

builder.Services.AddScoped<CreateCreditApplicationCommandHandler>();

builder.Services.AddScoped<SubmitCreditApplicationCommandHandler>();

builder.Services.AddScoped<GetCreditApplicationByIdQueryHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
