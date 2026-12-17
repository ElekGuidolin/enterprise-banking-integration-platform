
using EnterpriseBankingIntegration.Domain.Exceptions;
using EnterpriseBankingIntegration.Domain.ValueObjects;

namespace EnterpriseBankingIntegration.Domain.CreditApplications;

public static class CreditApplicationPolicy
{
    public const decimal MinimumAmount = 10_000m;

    public const decimal MaximumAmount = 10_000_000m;

    public const int MinimumTermInMonths = 6;

    public const int MaximumTermInMonths = 120;

    public const string SupportedCurrency = "USD";

    public static void Validate(Money requestedAmount, int termInMonths)
    {
        ArgumentNullException.ThrowIfNull(requestedAmount);

        if (requestedAmount.Currency != SupportedCurrency)
        {
            throw new DomainException($"Only {SupportedCurrency} is supported.");
        }

        if (requestedAmount.Amount < MinimumAmount ||
            requestedAmount.Amount > MaximumAmount)
        {
            throw new DomainException(
                $"The requested amount must be between " +
                $"{MinimumAmount} and {MaximumAmount}.");
        }

        if (termInMonths < MinimumTermInMonths ||
            termInMonths > MaximumTermInMonths)
        {
            throw new DomainException(
                $"The credit term must be between " +
                $"{MinimumTermInMonths} and " +
                $"{MaximumTermInMonths} months.");
        }
    }
}
