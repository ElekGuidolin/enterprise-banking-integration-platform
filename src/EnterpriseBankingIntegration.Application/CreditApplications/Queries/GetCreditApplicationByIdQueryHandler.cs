
using EnterpriseBankingIntegration.Application.Abstractions.Persistence;

namespace EnterpriseBankingIntegration.Application.CreditApplications.Queries;

public sealed class GetCreditApplicationByIdQueryHandler
{
    private readonly ICreditApplicationReadRepository _repository;

    public GetCreditApplicationByIdQueryHandler(
        ICreditApplicationReadRepository repository)
    {
        _repository = repository;
    }

    public Task<CreditApplicationDto?> HandleAsync(
        GetCreditApplicationByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            query.ApplicationId,
            cancellationToken);
    }
}
