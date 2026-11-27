using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class CreditTypeConfiguration : IEntityTypeConfiguration<CreditType>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<CreditType> builder)
    {
        builder.ToTable("CreditTypes").HasKey(ct => ct.Id);

        builder.Property(ct => ct.Id).HasColumnName("Id").IsRequired();
        builder.Property(ct => ct.Name).HasColumnName("Name").HasMaxLength(150).IsRequired();
        builder.Property(ct => ct.Description).HasColumnName("Description").HasMaxLength(500).IsRequired();
        builder.Property(ct => ct.CustomerType).HasColumnName("CustomerType").IsRequired();
        builder.Property(ct => ct.MinAmount).HasColumnName("MinAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(ct => ct.MaxAmount).HasColumnName("MaxAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(ct => ct.MinTermMonths).HasColumnName("MinTermMonths").IsRequired();
        builder.Property(ct => ct.MaxTermMonths).HasColumnName("MaxTermMonths").IsRequired();
        builder.Property(ct => ct.BaseInterestRate).HasColumnName("BaseInterestRate").HasPrecision(8, 4).IsRequired();
        builder.Property(ct => ct.MinCreditScore).HasColumnName("MinCreditScore").IsRequired();
        builder.Property(ct => ct.IsActive).HasColumnName("IsActive").IsRequired();
        builder.Property(ct => ct.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(ct => ct.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(ct => ct.DeletedDate).HasColumnName("DeletedDate");

        builder.HasIndex(ct => ct.Name, "UK_CreditTypes_Name").IsUnique();
        builder.HasQueryFilter(ct => !ct.DeletedDate.HasValue);

        builder.HasData(GetSeeds());
    }

    private static CreditType[] GetSeeds() =>
        [
            new CreditType
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                Name = "Bireysel Ihtiyac Kredisi",
                Description = "Bireysel musteriler icin nakit ihtiyac kredisi.",
                CustomerType = CustomerType.Individual,
                MinAmount = 5_000m,
                MaxAmount = 250_000m,
                MinTermMonths = 3,
                MaxTermMonths = 36,
                BaseInterestRate = 3.49m,
                MinCreditScore = 1100,
                IsActive = true,
                CreatedDate = SeedDate
            },
            new CreditType
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111102"),
                Name = "Konut Kredisi",
                Description = "Bireysel musteriler icin uzun vadeli konut finansmani.",
                CustomerType = CustomerType.Individual,
                MinAmount = 250_000m,
                MaxAmount = 10_000_000m,
                MinTermMonths = 12,
                MaxTermMonths = 120,
                BaseInterestRate = 2.79m,
                MinCreditScore = 1300,
                IsActive = true,
                CreatedDate = SeedDate
            },
            new CreditType
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111103"),
                Name = "Tasit Kredisi",
                Description = "Sifir ve ikinci el arac alimlari icin bireysel tasit kredisi.",
                CustomerType = CustomerType.Individual,
                MinAmount = 50_000m,
                MaxAmount = 2_000_000m,
                MinTermMonths = 6,
                MaxTermMonths = 48,
                BaseInterestRate = 3.15m,
                MinCreditScore = 1200,
                IsActive = true,
                CreatedDate = SeedDate
            },
            new CreditType
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111104"),
                Name = "KOBI Ticari Kredi",
                Description = "Kurumsal musteriler ve KOBI'ler icin isletme finansman kredisi.",
                CustomerType = CustomerType.Corporate,
                MinAmount = 100_000m,
                MaxAmount = 25_000_000m,
                MinTermMonths = 6,
                MaxTermMonths = 60,
                BaseInterestRate = 2.95m,
                MinCreditScore = 1250,
                IsActive = true,
                CreatedDate = SeedDate
            }
        ];
}
