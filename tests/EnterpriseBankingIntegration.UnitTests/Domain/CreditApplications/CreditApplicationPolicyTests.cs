
using System.Globalization;
using EnterpriseBankingIntegration.Domain.CreditApplications;
using EnterpriseBankingIntegration.Domain.Exceptions;
using EnterpriseBankingIntegration.Domain.ValueObjects;

namespace EnterpriseBankingIntegration.UnitTests.Domain.CreditApplications;

public sealed class CreditApplicationPolicyTests
{
    [Theory]
    [InlineData("10000.00")]
    [InlineData("10000.01")]
    [InlineData("50000.00")]
    [InlineData("9999999.99")]
    [InlineData("10000000.00")]
    public void Validate_WithValidAmount_ShouldNotThrow(
        string amount)
    {
        // Arrange
        var money = new Money(
            decimal.Parse(amount, CultureInfo.InvariantCulture),
            "USD");

        // Act
        var exception = Record.Exception(
            () => CreditApplicationPolicy.Validate(money, 36));

        // Assert
        Assert.Null(exception);
    }

    [Theory]
    [InlineData("9999.99")]
    [InlineData("10000000.01")]
    public void Validate_WithInvalidAmount_ShouldThrowDomainException(
        string amount)
    {
        // Arrange
        var money = new Money(
            decimal.Parse(amount, CultureInfo.InvariantCulture),
            "USD");

        // Act & Assert
        Assert.Throws<DomainException>(
            () => CreditApplicationPolicy.Validate(money, 36));
    }

    [Theory]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(36)]
    [InlineData(119)]
    [InlineData(120)]
    public void Validate_WithValidTerm_ShouldNotThrow(
        int termInMonths)
    {
        // Arrange
        var money = new Money(50_000m, "USD");

        // Act
        var exception = Record.Exception(
            () => CreditApplicationPolicy.Validate(
                money,
                termInMonths));

        // Assert
        Assert.Null(exception);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(121)]
    public void Validate_WithInvalidTerm_ShouldThrowDomainException(
        int termInMonths)
    {
        // Arrange
        var money = new Money(50_000m, "USD");

        // Act & Assert
        Assert.Throws<DomainException>(
            () => CreditApplicationPolicy.Validate(
                money,
                termInMonths));
    }

    [Theory]
    [InlineData("BRL")]
    [InlineData("EUR")]
    [InlineData("GBP")]
    public void Validate_WithUnsupportedCurrency_ShouldThrowDomainException(
        string currency)
    {
        // Arrange
        var money = new Money(50_000m, currency);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => CreditApplicationPolicy.Validate(money, 36));
    }

    [Fact]
    public void Validate_WithNullMoney_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => CreditApplicationPolicy.Validate(null!, 36));
    }
}
