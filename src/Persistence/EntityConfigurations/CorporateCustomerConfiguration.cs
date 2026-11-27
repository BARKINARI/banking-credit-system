using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CorporateCustomerConfiguration : IEntityTypeConfiguration<CorporateCustomer>
{
    public void Configure(EntityTypeBuilder<CorporateCustomer> builder)
    {
        builder.ToTable("CorporateCustomers");

        builder.Property(cc => cc.CompanyName).HasColumnName("CompanyName").HasMaxLength(200).IsRequired();
        builder.Property(cc => cc.TaxNumber).HasColumnName("TaxNumber").HasMaxLength(10).IsRequired();
        builder.Property(cc => cc.TaxOffice).HasColumnName("TaxOffice").HasMaxLength(150).IsRequired();
        builder.Property(cc => cc.AuthorizedPersonName).HasColumnName("AuthorizedPersonName").HasMaxLength(150).IsRequired();
        builder.Property(cc => cc.FoundationDate).HasColumnName("FoundationDate").IsRequired();
        builder.Property(cc => cc.AnnualRevenue).HasColumnName("AnnualRevenue").HasPrecision(18, 2).IsRequired();

        builder.HasIndex(cc => cc.TaxNumber, "UK_CorporateCustomers_TaxNumber").IsUnique();
    }
}
