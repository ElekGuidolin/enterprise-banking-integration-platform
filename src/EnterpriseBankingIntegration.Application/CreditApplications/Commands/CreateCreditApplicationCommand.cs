
namespace EnterpriseBankingIntegration.Application.CreditApplications.Commands;

public sealed record CreateCreditApplicationCommand(
    Guid CustomerId,
    decimal Amount,
    string Currency,
    int TermInMonths);
