using Dapper;
using EnterpriseBankingIntegration.Application.Abstractions.Persistence;
using EnterpriseBankingIntegration.Application.CreditApplications.Queries;
using EnterpriseBankingIntegration.Infrastructure.Persistence.Connections;

namespace EnterpriseBankingIntegration.Infrastructure.Persistence.Repositories;

public sealed class CreditApplicationReadRepository
    : ICreditApplicationReadRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public CreditApplicationReadRepository(
        SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<CreditApplicationDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                Id,
                CustomerId,
                RequestedAmount,
                Currency,
                TermInMonths,
                Status,
                CreatedAt,
                SubmittedAt,
                ReviewedAt,
                DecidedAt,
                RejectionReason
            FROM dbo.CreditApplications
            WHERE Id = @Id;
            """;

        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new { Id = id },
            cancellationToken: cancellationToken);

        return await connection
            .QuerySingleOrDefaultAsync<CreditApplicationDto>(
                command);
    }
}
