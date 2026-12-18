using EnterpriseBankingIntegration.Application.Abstractions.Persistence;
using EnterpriseBankingIntegration.Domain.CreditApplications;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseBankingIntegration.Infrastructure.Persistence.Repositories;

public sealed class CreditApplicationRepository
    : ICreditApplicationRepository
{
    private readonly BankingDbContext _dbContext;

    public CreditApplicationRepository(
        BankingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CreditApplication?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.CreditApplications
            .SingleOrDefaultAsync(
                application => application.Id == id,
                cancellationToken);
    }

    public async Task AddAsync(
        CreditApplication application,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.CreditApplications.AddAsync(
            application,
            cancellationToken);
    }
}
