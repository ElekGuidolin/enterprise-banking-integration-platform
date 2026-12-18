
using EnterpriseBankingIntegration.Domain.CreditApplications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseBankingIntegration.Infrastructure.Persistence.Configurations;

public sealed class CreditApplicationConfiguration
    : IEntityTypeConfiguration<CreditApplication>
{
    public void Configure(
        EntityTypeBuilder<CreditApplication> builder)
    {
        builder.ToTable("CreditApplications", "dbo");

        builder.HasKey(application => application.Id);

        builder.Property(application => application.Id)
            .ValueGeneratedNever();

        builder.Property(application => application.CustomerId)
            .IsRequired();

        builder.ComplexProperty(
            application => application.RequestedAmount,
            money =>
            {
                money.IsRequired();

                money.Property(value => value.Amount)
                    .HasColumnName("RequestedAmount")
                    .HasPrecision(19, 4)
                    .IsRequired();

                money.Property(value => value.Currency)
                    .HasColumnName("Currency")
                    .HasColumnType("char(3)")
                    .IsRequired();
            });

        builder.Property(application => application.TermInMonths)
            .IsRequired();

        builder.Property(application => application.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(application => application.CreatedAt)
            .IsRequired();

        builder.Property(application => application.SubmittedAt);

        builder.Property(application => application.ReviewedAt);

        builder.Property(application => application.DecidedAt);

        builder.Property(application => application.RejectionReason)
            .HasMaxLength(1000);

        builder.HasIndex(application => application.CustomerId);

        builder.HasIndex(application => new
        {
            application.Status,
            application.CreatedAt
        });
    }
}
