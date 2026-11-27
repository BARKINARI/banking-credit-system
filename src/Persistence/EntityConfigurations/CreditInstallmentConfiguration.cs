using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CreditInstallmentConfiguration : IEntityTypeConfiguration<CreditInstallment>
{
    public void Configure(EntityTypeBuilder<CreditInstallment> builder)
    {
        builder.ToTable("CreditInstallments").HasKey(ci => ci.Id);

        builder.Property(ci => ci.Id).HasColumnName("Id").IsRequired();
        builder.Property(ci => ci.CreditApplicationId).HasColumnName("CreditApplicationId").IsRequired();
        builder.Property(ci => ci.InstallmentNumber).HasColumnName("InstallmentNumber").IsRequired();
        builder.Property(ci => ci.DueDate).HasColumnName("DueDate").IsRequired();
        builder.Property(ci => ci.PrincipalAmount).HasColumnName("PrincipalAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(ci => ci.InterestAmount).HasColumnName("InterestAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(ci => ci.TotalAmount).HasColumnName("TotalAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(ci => ci.Status).HasColumnName("Status").IsRequired();
        builder.Property(ci => ci.PaidDate).HasColumnName("PaidDate");
        builder.Property(ci => ci.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(ci => ci.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(ci => ci.DeletedDate).HasColumnName("DeletedDate");

        builder.HasIndex(ci => new { ci.CreditApplicationId, ci.InstallmentNumber }, "UK_CreditInstallments_App_Number").IsUnique();
        builder.HasQueryFilter(ci => !ci.DeletedDate.HasValue);

        builder.HasOne(ci => ci.CreditApplication).WithMany(ca => ca.Installments).HasForeignKey(ci => ci.CreditApplicationId);
    }
}
