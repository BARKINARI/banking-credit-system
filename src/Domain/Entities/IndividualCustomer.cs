namespace Domain.Entities;

public class IndividualCustomer : Customer
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NationalIdentity { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public decimal MonthlyIncome { get; set; }
}
