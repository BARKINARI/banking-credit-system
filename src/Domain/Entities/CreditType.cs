using Domain.Enums;
using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;

public class CreditType : Entity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public int MinCreditScore { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual ICollection<CreditApplication> CreditApplications { get; set; } = [];
}
