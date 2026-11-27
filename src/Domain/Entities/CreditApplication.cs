using Domain.Enums;
using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;

public class CreditApplication : Entity<Guid>
{
    public Guid CustomerId { get; set; }
    public Guid CreditTypeId { get; set; }
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }
    public decimal AppliedInterestRate { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public decimal TotalRepaymentAmount { get; set; }
    public CreditApplicationStatus Status { get; set; } = CreditApplicationStatus.Pending;
    public string? RejectionReason { get; set; }
    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
    public DateTime? DecisionDate { get; set; }

    public virtual Customer Customer { get; set; } = default!;
    public virtual CreditType CreditType { get; set; } = default!;
    public virtual ICollection<CreditInstallment> Installments { get; set; } = [];
}
