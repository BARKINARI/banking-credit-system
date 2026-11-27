namespace WebUI.Models;

public class UserListItemDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}

public class OperationClaimItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class UserOperationClaimItemDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int OperationClaimId { get; set; }
}

public class UsersManagementViewModel
{
    public List<UserListItemDto> Users { get; set; } = [];
    public List<OperationClaimItemDto> Claims { get; set; } = [];
    public List<UserOperationClaimItemDto> UserClaims { get; set; } = [];
}

public class DashboardViewModel
{
    public int TotalIndividualCustomers { get; set; }
    public int TotalCorporateCustomers { get; set; }
    public int TotalCreditTypes { get; set; }
    public int TotalApplications { get; set; }
    public int PendingApplications { get; set; }
    public int ApprovedApplications { get; set; }
    public int RejectedApplications { get; set; }
    public int CancelledApplications { get; set; }
    public decimal TotalApprovedVolume { get; set; }
    public List<CreditApplicationListItemDto> RecentApplications { get; set; } = [];
    public List<CreditTypeDto> CreditTypes { get; set; } = [];
}
