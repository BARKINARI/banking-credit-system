using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class IndividualCustomerConfiguration : IEntityTypeConfiguration<IndividualCustomer>
{
    public void Configure(EntityTypeBuilder<IndividualCustomer> builder)
    {
        builder.ToTable("IndividualCustomers");

        builder.Property(ic => ic.FirstName).HasColumnName("FirstName").HasMaxLength(100).IsRequired();
        builder.Property(ic => ic.LastName).HasColumnName("LastName").HasMaxLength(100).IsRequired();
        builder.Property(ic => ic.NationalIdentity).HasColumnName("NationalIdentity").HasMaxLength(11).IsRequired();
        builder.Property(ic => ic.DateOfBirth).HasColumnName("DateOfBirth").IsRequired();
        builder.Property(ic => ic.MonthlyIncome).HasColumnName("MonthlyIncome").HasPrecision(18, 2).IsRequired();

        builder.HasIndex(ic => ic.NationalIdentity, "UK_IndividualCustomers_NationalIdentity").IsUnique();
    }
}
