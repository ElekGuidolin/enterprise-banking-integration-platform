
using EnterpriseBankingIntegration.Domain.CreditApplications;

namespace EnterpriseBankingIntegration.Application.Abstractions.Persistence;

public interface ICreditApplicationRepository
{
    Task<CreditApplication?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        CreditApplication application,
        CancellationToken cancellationToken = default);
}
