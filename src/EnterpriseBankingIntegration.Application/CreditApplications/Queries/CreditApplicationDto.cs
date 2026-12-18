
namespace EnterpriseBankingIntegration.Application.CreditApplications.Queries;

public sealed class CreditApplicationDto
{
    public Guid Id { get; init; }

    public Guid CustomerId { get; init; }

    public decimal RequestedAmount { get; init; }

    public string Currency { get; init; } = string.Empty;

    public int TermInMonths { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? SubmittedAt { get; init; }

    public DateTimeOffset? ReviewedAt { get; init; }

    public DateTimeOffset? DecidedAt { get; init; }

    public string? RejectionReason { get; init; }
}
