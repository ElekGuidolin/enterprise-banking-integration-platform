
using EnterpriseBankingIntegration.Domain.Exceptions;
using EnterpriseBankingIntegration.Domain.ValueObjects;

namespace EnterpriseBankingIntegration.UnitTests.Domain.ValueObjects;

public sealed class MoneyTests
{
    [Fact]
    public void Constructor_WithValidValues_ShouldCreateMoney()
    {
        // Arrange
        const decimal amount = 50_000m;
        const string currency = "USD";

        // Act
        var money = new Money(amount, currency);

        // Assert
        Assert.Equal(amount, money.Amount);
        Assert.Equal(currency, money.Currency);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10000)]
    public void Constructor_WithInvalidAmount_ShouldThrowDomainException(
        int amount)
    {
        // Act
        var exception = Assert.Throws<DomainException>(
            () => new Money(amount, "USD"));

        // Assert
        Assert.Equal(
            "The monetary amount must be greater than zero.",
            exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("US")]
    [InlineData("USDD")]
    [InlineData("U1D")]
    [InlineData("U$D")]
    public void Constructor_WithInvalidCurrency_ShouldThrowDomainException(
        string? currency)
    {
        // Act & Assert
        Assert.Throws<DomainException>(
            () => new Money(50_000m, currency!));
    }

    [Theory]
    [InlineData("usd", "USD")]
    [InlineData(" UsD ", "USD")]
    [InlineData("eur", "EUR")]
    public void Constructor_ShouldNormalizeCurrency(
        string currency,
        string expectedCurrency)
    {
        // Act
        var money = new Money(50_000m, currency);

        // Assert
        Assert.Equal(expectedCurrency, money.Currency);
    }

    [Fact]
    public void Equality_WithSameValues_ShouldReturnTrue()
    {
        // Arrange
        var first = new Money(50_000m, "USD");
        var second = new Money(50_000m, "USD");

        // Act & Assert
        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void Equality_WithDifferentAmounts_ShouldReturnFalse()
    {
        // Arrange
        var first = new Money(50_000m, "USD");
        var second = new Money(60_000m, "USD");

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_WithDifferentCurrencies_ShouldReturnFalse()
    {
        // Arrange
        var first = new Money(50_000m, "USD");
        var second = new Money(50_000m, "EUR");

        // Act & Assert
        Assert.NotEqual(first, second);
    }
}
