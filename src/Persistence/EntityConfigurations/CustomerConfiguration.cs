using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers").HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("Id").IsRequired();
        builder.Property(c => c.UserId).HasColumnName("UserId");
        builder.Property(c => c.CustomerNumber).HasColumnName("CustomerNumber").HasMaxLength(32).IsRequired();
        builder.Property(c => c.PhoneNumber).HasColumnName("PhoneNumber").HasMaxLength(20).IsRequired();
        builder.Property(c => c.Email).HasColumnName("Email").HasMaxLength(256).IsRequired();
        builder.Property(c => c.Address).HasColumnName("Address").HasMaxLength(500).IsRequired();
        builder.Property(c => c.CreditScore).HasColumnName("CreditScore").IsRequired();
        builder.Property(c => c.IsActive).HasColumnName("IsActive").IsRequired();
        builder.Property(c => c.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(c => c.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(c => c.DeletedDate).HasColumnName("DeletedDate");

        builder.HasIndex(c => c.CustomerNumber, "UK_Customers_CustomerNumber").IsUnique();
        builder.HasIndex(c => c.Email, "UK_Customers_Email").IsUnique();
        builder.HasIndex(c => c.UserId, "UK_Customers_UserId").IsUnique();

        builder.HasQueryFilter(c => !c.DeletedDate.HasValue);

        builder.HasOne(c => c.User).WithOne(u => u.Customer).HasForeignKey<Customer>(c => c.UserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasMany(c => c.CreditApplications).WithOne(ca => ca.Customer).HasForeignKey(ca => ca.CustomerId);
    }
}
