using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;

public abstract class Customer : Entity<Guid>
{
    public Guid? UserId { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; } = true;

    public virtual User? User { get; set; }
    public virtual ICollection<CreditApplication> CreditApplications { get; set; } = [];
}
