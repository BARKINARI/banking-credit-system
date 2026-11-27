using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CreditApplicationConfiguration : IEntityTypeConfiguration<CreditApplication>
{
    public void Configure(EntityTypeBuilder<CreditApplication> builder)
    {
        builder.ToTable("CreditApplications").HasKey(ca => ca.Id);

        builder.Property(ca => ca.Id).HasColumnName("Id").IsRequired();
        builder.Property(ca => ca.CustomerId).HasColumnName("CustomerId").IsRequired();
        builder.Property(ca => ca.CreditTypeId).HasColumnName("CreditTypeId").IsRequired();
        builder.Property(ca => ca.RequestedAmount).HasColumnName("RequestedAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(ca => ca.RequestedTermMonths).HasColumnName("RequestedTermMonths").IsRequired();
        builder.Property(ca => ca.AppliedInterestRate).HasColumnName("AppliedInterestRate").HasPrecision(8, 4).IsRequired();
        builder.Property(ca => ca.MonthlyInstallment).HasColumnName("MonthlyInstallment").HasPrecision(18, 2).IsRequired();
        builder.Property(ca => ca.TotalRepaymentAmount).HasColumnName("TotalRepaymentAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(ca => ca.Status).HasColumnName("Status").IsRequired();
        builder.Property(ca => ca.RejectionReason).HasColumnName("RejectionReason").HasMaxLength(500);
        builder.Property(ca => ca.ApplicationDate).HasColumnName("ApplicationDate").IsRequired();
        builder.Property(ca => ca.DecisionDate).HasColumnName("DecisionDate");
        builder.Property(ca => ca.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(ca => ca.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(ca => ca.DeletedDate).HasColumnName("DeletedDate");

        builder.HasIndex(ca => new { ca.CustomerId, ca.Status }, "IX_CreditApplications_CustomerId_Status");
        builder.HasQueryFilter(ca => !ca.DeletedDate.HasValue);

        builder.HasOne(ca => ca.Customer).WithMany(c => c.CreditApplications).HasForeignKey(ca => ca.CustomerId);
        builder.HasOne(ca => ca.CreditType).WithMany(ct => ct.CreditApplications).HasForeignKey(ca => ca.CreditTypeId);
        builder.HasMany(ca => ca.Installments).WithOne(ci => ci.CreditApplication).HasForeignKey(ci => ci.CreditApplicationId);
    }
}
