
using EnterpriseBankingIntegration.Application.Abstractions.Persistence;
using EnterpriseBankingIntegration.Domain.CreditApplications;
using EnterpriseBankingIntegration.Domain.ValueObjects;

namespace EnterpriseBankingIntegration.Application.CreditApplications.Commands;

public sealed class CreateCreditApplicationCommandHandler
{
    private readonly ICreditApplicationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCreditApplicationCommandHandler(
        ICreditApplicationRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(
        CreateCreditApplicationCommand command,
        CancellationToken cancellationToken = default)
    {
        var money = new Money(
            command.Amount,
            command.Currency);

        var application = CreditApplication.Create(
            command.CustomerId,
            money,
            command.TermInMonths);

        await _repository.AddAsync(
            application,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return application.Id;
    }
}
