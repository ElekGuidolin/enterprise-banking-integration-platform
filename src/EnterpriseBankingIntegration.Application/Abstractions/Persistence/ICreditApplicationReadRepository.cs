
using EnterpriseBankingIntegration.Application.CreditApplications.Queries;

namespace EnterpriseBankingIntegration.Application.Abstractions.Persistence;

public interface ICreditApplicationReadRepository
{
    Task<CreditApplicationDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
