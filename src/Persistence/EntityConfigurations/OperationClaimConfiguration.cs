using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NArchitecture.Core.Security.Constants;

namespace Persistence.EntityConfigurations;

public class OperationClaimConfiguration : IEntityTypeConfiguration<OperationClaim>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<OperationClaim> builder)
    {
        builder.ToTable("OperationClaims").HasKey(oc => oc.Id);

        builder.Property(oc => oc.Id).HasColumnName("Id").IsRequired();
        builder.Property(oc => oc.Name).HasColumnName("Name").HasMaxLength(150).IsRequired();
        builder.Property(oc => oc.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(oc => oc.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(oc => oc.DeletedDate).HasColumnName("DeletedDate");

        builder.HasIndex(oc => oc.Name, "UK_OperationClaims_Name").IsUnique();
        builder.HasQueryFilter(oc => !oc.DeletedDate.HasValue);

        builder.HasData(GetSeeds());
    }

    private static IEnumerable<OperationClaim> GetSeeds()
    {
        string[] claimNames =
        [
            GeneralOperationClaims.Admin,
            "Users.Admin",
            "Users.Read",
            "Users.Write",
            "Users.Create",
            "Users.Update",
            "Users.Delete",
            "OperationClaims.Admin",
            "OperationClaims.Read",
            "OperationClaims.Write",
            "OperationClaims.Create",
            "OperationClaims.Update",
            "OperationClaims.Delete",
            "UserOperationClaims.Admin",
            "UserOperationClaims.Read",
            "UserOperationClaims.Write",
            "UserOperationClaims.Create",
            "UserOperationClaims.Update",
            "UserOperationClaims.Delete",
            "IndividualCustomers.Admin",
            "IndividualCustomers.Read",
            "IndividualCustomers.Write",
            "IndividualCustomers.Create",
            "IndividualCustomers.Update",
            "IndividualCustomers.Delete",
            "CorporateCustomers.Admin",
            "CorporateCustomers.Read",
            "CorporateCustomers.Write",
            "CorporateCustomers.Create",
            "CorporateCustomers.Update",
            "CorporateCustomers.Delete",
            "CreditTypes.Admin",
            "CreditTypes.Read",
            "CreditTypes.Write",
            "CreditTypes.Create",
            "CreditTypes.Update",
            "CreditTypes.Delete",
            "CreditApplications.Admin",
            "CreditApplications.Read",
            "CreditApplications.Write",
            "CreditApplications.Create",
            "CreditApplications.Approve",
            "CreditApplications.Reject",
            "CreditApplications.Cancel"
        ];

        for (int i = 0; i < claimNames.Length; i++)
        {
            yield return new OperationClaim
            {
                Id = i + 1,
                Name = claimNames[i],
                CreatedDate = SeedDate
            };
        }
    }
}
