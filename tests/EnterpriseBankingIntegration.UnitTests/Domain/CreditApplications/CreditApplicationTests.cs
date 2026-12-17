
using EnterpriseBankingIntegration.Domain.CreditApplications;
using EnterpriseBankingIntegration.Domain.Exceptions;
using EnterpriseBankingIntegration.Domain.ValueObjects;

namespace EnterpriseBankingIntegration.UnitTests.Domain.CreditApplications;

public sealed class CreditApplicationTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateDraftApplication()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var amount = new Money(250_000m, "USD");

        // Act
        var application = CreditApplication.Create(
            customerId,
            amount,
            36);

        // Assert
        Assert.NotEqual(Guid.Empty, application.Id);
        Assert.Equal(customerId, application.CustomerId);
        Assert.Equal(amount, application.RequestedAmount);
        Assert.Equal(36, application.TermInMonths);

        Assert.Equal(
            CreditApplicationStatus.Draft,
            application.Status);

        Assert.NotEqual(default, application.CreatedAt);
        Assert.Null(application.SubmittedAt);
        Assert.Null(application.ReviewedAt);
        Assert.Null(application.DecidedAt);
        Assert.Null(application.RejectionReason);
    }

    [Fact]
    public void Create_WithEmptyCustomerId_ShouldThrowDomainException()
    {
        // Arrange
        var amount = new Money(250_000m, "USD");

        // Act & Assert
        Assert.Throws<DomainException>(
            () => CreditApplication.Create(
                Guid.Empty,
                amount,
                36));
    }

    [Fact]
    public void Create_WithInvalidAmount_ShouldThrowDomainException()
    {
        // Arrange
        var amount = new Money(5_000m, "USD");

        // Act & Assert
        Assert.Throws<DomainException>(
            () => CreditApplication.Create(
                Guid.NewGuid(),
                amount,
                36));
    }

    [Fact]
    public void Create_WithInvalidTerm_ShouldThrowDomainException()
    {
        // Arrange
        var amount = new Money(250_000m, "USD");

        // Act & Assert
        Assert.Throws<DomainException>(
            () => CreditApplication.Create(
                Guid.NewGuid(),
                amount,
                121));
    }

    [Fact]
    public void Create_WithUnsupportedCurrency_ShouldThrowDomainException()
    {
        // Arrange
        var amount = new Money(250_000m, "BRL");

        // Act & Assert
        Assert.Throws<DomainException>(
            () => CreditApplication.Create(
                Guid.NewGuid(),
                amount,
                36));
    }

    [Fact]
    public void Submit_WhenDraft_ShouldChangeStatusToSubmitted()
    {
        // Arrange
        var application = CreateDraftApplication();

        // Act
        application.Submit();

        // Assert
        Assert.Equal(
            CreditApplicationStatus.Submitted,
            application.Status);

        Assert.NotNull(application.SubmittedAt);
    }

    [Fact]
    public void StartReview_WhenSubmitted_ShouldChangeStatusToUnderReview()
    {
        // Arrange
        var application = CreateDraftApplication();
        application.Submit();

        // Act
        application.StartReview();

        // Assert
        Assert.Equal(
            CreditApplicationStatus.UnderReview,
            application.Status);

        Assert.NotNull(application.ReviewedAt);
    }

    [Fact]
    public void Approve_WhenUnderReview_ShouldChangeStatusToApproved()
    {
        // Arrange
        var application = CreateUnderReviewApplication();

        // Act
        application.Approve();

        // Assert
        Assert.Equal(
            CreditApplicationStatus.Approved,
            application.Status);

        Assert.NotNull(application.DecidedAt);
        Assert.Null(application.RejectionReason);
    }

    [Fact]
    public void Reject_WhenUnderReview_ShouldChangeStatusToRejected()
    {
        // Arrange
        var application = CreateUnderReviewApplication();
        const string reason = "Insufficient credit score";

        // Act
        application.Reject(reason);

        // Assert
        Assert.Equal(
            CreditApplicationStatus.Rejected,
            application.Status);

        Assert.Equal(reason, application.RejectionReason);
        Assert.NotNull(application.DecidedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Reject_WithInvalidReason_ShouldThrowDomainException(
        string? reason)
    {
        // Arrange
        var application = CreateUnderReviewApplication();

        // Act & Assert
        Assert.Throws<DomainException>(
            () => application.Reject(reason!));

        Assert.Equal(
            CreditApplicationStatus.UnderReview,
            application.Status);

        Assert.Null(application.DecidedAt);
        Assert.Null(application.RejectionReason);
    }

    [Fact]
    public void Reject_WithWhitespaceInReason_ShouldTrimReason()
    {
        // Arrange
        var application = CreateUnderReviewApplication();

        // Act
        application.Reject("  Insufficient credit score  ");

        // Assert
        Assert.Equal(
            "Insufficient credit score",
            application.RejectionReason);
    }

    [Theory]
    [InlineData(CreditApplicationStatus.Draft, "StartReview")]
    [InlineData(CreditApplicationStatus.Draft, "Approve")]
    [InlineData(CreditApplicationStatus.Draft, "Reject")]

    [InlineData(CreditApplicationStatus.Submitted, "Submit")]
    [InlineData(CreditApplicationStatus.Submitted, "Approve")]
    [InlineData(CreditApplicationStatus.Submitted, "Reject")]

    [InlineData(CreditApplicationStatus.UnderReview, "Submit")]
    [InlineData(CreditApplicationStatus.UnderReview, "StartReview")]

    [InlineData(CreditApplicationStatus.Approved, "Submit")]
    [InlineData(CreditApplicationStatus.Approved, "StartReview")]
    [InlineData(CreditApplicationStatus.Approved, "Approve")]
    [InlineData(CreditApplicationStatus.Approved, "Reject")]

    [InlineData(CreditApplicationStatus.Rejected, "Submit")]
    [InlineData(CreditApplicationStatus.Rejected, "StartReview")]
    [InlineData(CreditApplicationStatus.Rejected, "Approve")]
    [InlineData(CreditApplicationStatus.Rejected, "Reject")]
    public void Transition_WhenNotAllowed_ShouldThrowAndPreserveState(
        CreditApplicationStatus initialStatus,
        string operation)
    {
        // Arrange
        var application = CreateApplicationInStatus(initialStatus);

        var submittedAt = application.SubmittedAt;
        var reviewedAt = application.ReviewedAt;
        var decidedAt = application.DecidedAt;
        var rejectionReason = application.RejectionReason;

        // Act
        var action = GetOperation(application, operation);

        // Assert
        Assert.Throws<DomainException>(action);

        Assert.Equal(initialStatus, application.Status);
        Assert.Equal(submittedAt, application.SubmittedAt);
        Assert.Equal(reviewedAt, application.ReviewedAt);
        Assert.Equal(decidedAt, application.DecidedAt);
        Assert.Equal(rejectionReason, application.RejectionReason);
    }

    private static CreditApplication CreateDraftApplication()
    {
        return CreditApplication.Create(
            Guid.NewGuid(),
            new Money(250_000m, "USD"),
            36);
    }

    private static CreditApplication CreateUnderReviewApplication()
    {
        var application = CreateDraftApplication();

        application.Submit();
        application.StartReview();

        return application;
    }

    private static CreditApplication CreateApplicationInStatus(
        CreditApplicationStatus status)
    {
        var application = CreateDraftApplication();

        switch (status)
        {
            case CreditApplicationStatus.Draft:
                break;

            case CreditApplicationStatus.Submitted:
                application.Submit();
                break;

            case CreditApplicationStatus.UnderReview:
                application.Submit();
                application.StartReview();
                break;

            case CreditApplicationStatus.Approved:
                application.Submit();
                application.StartReview();
                application.Approve();
                break;

            case CreditApplicationStatus.Rejected:
                application.Submit();
                application.StartReview();
                application.Reject("Initial rejection reason");
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(status));
        }

        return application;
    }

    private static Action GetOperation(
        CreditApplication application,
        string operation)
    {
        return operation switch
        {
            "Submit" => application.Submit,
            "StartReview" => application.StartReview,
            "Approve" => application.Approve,
            "Reject" => () => application.Reject("New rejection reason"),

            _ => throw new ArgumentOutOfRangeException(nameof(operation))
        };
    }
}
