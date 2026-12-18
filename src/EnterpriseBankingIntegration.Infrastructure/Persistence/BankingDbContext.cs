
using EnterpriseBankingIntegration.Application.Abstractions.Persistence;
using EnterpriseBankingIntegration.Domain.CreditApplications;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseBankingIntegration.Infrastructure.Persistence;

public sealed class BankingDbContext
    : DbContext, IUnitOfWork
{
    public BankingDbContext(
        DbContextOptions<BankingDbContext> options)
        : base(options)
    {
    }

    public DbSet<CreditApplication> CreditApplications
        => Set<CreditApplication>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BankingDbContext).Assembly);
    }
}
