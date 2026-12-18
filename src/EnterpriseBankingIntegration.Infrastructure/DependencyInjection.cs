using EnterpriseBankingIntegration.Application.Abstractions.Persistence;
using EnterpriseBankingIntegration.Infrastructure.Persistence;
using EnterpriseBankingIntegration.Infrastructure.Persistence.Connections;
using EnterpriseBankingIntegration.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseBankingIntegration.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            connectionString);

        services.AddDbContext<BankingDbContext>(
            options =>
            {
                options.UseSqlServer(
                    connectionString,
                    sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure();
                    });
            });

        services.AddScoped<ICreditApplicationRepository,
            CreditApplicationRepository>();

        services.AddScoped<IUnitOfWork>(
            serviceProvider =>
                serviceProvider
                    .GetRequiredService<BankingDbContext>());

        services.AddSingleton(
            new SqlConnectionFactory(connectionString));

        services.AddScoped<ICreditApplicationReadRepository,
            CreditApplicationReadRepository>();

        return services;
    }
}
