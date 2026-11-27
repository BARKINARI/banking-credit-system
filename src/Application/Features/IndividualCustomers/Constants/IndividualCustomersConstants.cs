namespace Application.Features.IndividualCustomers.Constants;

public static class IndividualCustomersOperationClaims
{
    private const string _section = "IndividualCustomers";

    public const string Admin = $"{_section}.Admin";
    public const string Read = $"{_section}.Read";
    public const string Write = $"{_section}.Write";
    public const string Create = $"{_section}.Create";
    public const string Update = $"{_section}.Update";
    public const string Delete = $"{_section}.Delete";
}

public static class IndividualCustomersMessages
{
    public const string SectionName = "IndividualCustomers";

    public const string NotExists = "NotExists";
    public const string NationalIdentityAlreadyExists = "NationalIdentityAlreadyExists";
    public const string EmailAlreadyExists = "EmailAlreadyExists";
    public const string CustomerMustBeAdult = "CustomerMustBeAdult";
    public const string HasActiveCreditApplications = "HasActiveCreditApplications";
    public const string LinkedUserNotExists = "LinkedUserNotExists";
    public const string UserAlreadyLinkedToAnotherCustomer = "UserAlreadyLinkedToAnotherCustomer";
}
