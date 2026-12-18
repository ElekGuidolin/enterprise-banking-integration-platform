
using EnterpriseBankingIntegration.Application.Abstractions.Persistence;

namespace EnterpriseBankingIntegration.Application.CreditApplications.Commands;

public sealed class SubmitCreditApplicationCommandHandler
{
    private readonly ICreditApplicationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitCreditApplicationCommandHandler(
        ICreditApplicationRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> HandleAsync(
        SubmitCreditApplicationCommand command,
        CancellationToken cancellationToken = default)
    {
        var application = await _repository.GetByIdAsync(
            command.ApplicationId,
            cancellationToken);

        if (application is null)
        {
            return false;
        }

        application.Submit();

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}
