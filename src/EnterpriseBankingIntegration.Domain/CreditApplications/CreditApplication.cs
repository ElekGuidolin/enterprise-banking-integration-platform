
using EnterpriseBankingIntegration.Domain.Common;
using EnterpriseBankingIntegration.Domain.Exceptions;
using EnterpriseBankingIntegration.Domain.ValueObjects;

namespace EnterpriseBankingIntegration.Domain.CreditApplications;

public sealed class CreditApplication : Entity
{
    public Guid CustomerId { get; private set; }

    public Money RequestedAmount { get; private set; }

    public int TermInMonths { get; private set; }

    public CreditApplicationStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? SubmittedAt { get; private set; }

    public DateTimeOffset? ReviewedAt { get; private set; }

    public DateTimeOffset? DecidedAt { get; private set; }

    public string? RejectionReason { get; private set; }

    private CreditApplication()
    {
        RequestedAmount = null!;
    }

    private CreditApplication(
        Guid customerId,
        Money requestedAmount,
        int termInMonths)
    {
        if (customerId == Guid.Empty)
        {
            throw new DomainException("A valid corporate customer is required.");
        }

        CreditApplicationPolicy.Validate(
            requestedAmount,
            termInMonths);

        CustomerId = customerId;
        RequestedAmount = requestedAmount;
        TermInMonths = termInMonths;

        Status = CreditApplicationStatus.Draft;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static CreditApplication Create(
        Guid customerId,
        Money requestedAmount,
        int termInMonths)
    {
        return new CreditApplication(
            customerId,
            requestedAmount,
            termInMonths);
    }

    public void Submit()
    {
        EnsureStatus(CreditApplicationStatus.Draft);

        Status = CreditApplicationStatus.Submitted;
        SubmittedAt = DateTimeOffset.UtcNow;
    }

    public void StartReview()
    {
        EnsureStatus(CreditApplicationStatus.Submitted);

        Status = CreditApplicationStatus.UnderReview;
        ReviewedAt = DateTimeOffset.UtcNow;
    }

    public void Approve()
    {
        EnsureStatus(CreditApplicationStatus.UnderReview);

        Status = CreditApplicationStatus.Approved;
        DecidedAt = DateTimeOffset.UtcNow;
    }

    public void Reject(string reason)
    {
        EnsureStatus(CreditApplicationStatus.UnderReview);

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("A rejection reason is required.");
        }

        RejectionReason = reason.Trim();

        Status = CreditApplicationStatus.Rejected;
        DecidedAt = DateTimeOffset.UtcNow;
    }

    private void EnsureStatus(CreditApplicationStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new DomainException(
                $"The operation requires status " +
                $"{expectedStatus}, but the current " +
                $"status is {Status}.");
        }
    }
}
