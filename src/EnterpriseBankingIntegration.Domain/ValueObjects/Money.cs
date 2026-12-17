
using EnterpriseBankingIntegration.Domain.Exceptions;

namespace EnterpriseBankingIntegration.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }

    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount <= 0)
        {
            throw new DomainException("The monetary amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new DomainException("Currency is required.");
        }

        var normalizedCurrency = currency.Trim().ToUpperInvariant();

        if (normalizedCurrency.Length != 3 ||
            !normalizedCurrency.All(c => c is >= 'A' and <= 'Z'))
        {
            throw new DomainException("Currency must contain three ASCII letters.");
        }

        Amount = amount;
        Currency = normalizedCurrency;
    }
}
