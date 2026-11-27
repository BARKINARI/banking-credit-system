namespace Application.Features.CorporateCustomers.Constants;

public static class CorporateCustomersOperationClaims
{
    private const string _section = "CorporateCustomers";

    public const string Admin = $"{_section}.Admin";
    public const string Read = $"{_section}.Read";
    public const string Write = $"{_section}.Write";
    public const string Create = $"{_section}.Create";
    public const string Update = $"{_section}.Update";
    public const string Delete = $"{_section}.Delete";
}

public static class CorporateCustomersMessages
{
    public const string SectionName = "CorporateCustomers";

    public const string NotExists = "NotExists";
    public const string TaxNumberAlreadyExists = "TaxNumberAlreadyExists";
    public const string EmailAlreadyExists = "EmailAlreadyExists";
    public const string HasActiveCreditApplications = "HasActiveCreditApplications";
    public const string LinkedUserNotExists = "LinkedUserNotExists";
    public const string UserAlreadyLinkedToAnotherCustomer = "UserAlreadyLinkedToAnotherCustomer";
}
