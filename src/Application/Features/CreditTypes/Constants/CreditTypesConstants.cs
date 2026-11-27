namespace Application.Features.CreditTypes.Constants;

public static class CreditTypesOperationClaims
{
    private const string _section = "CreditTypes";

    public const string Admin = $"{_section}.Admin";
    public const string Read = $"{_section}.Read";
    public const string Write = $"{_section}.Write";
    public const string Create = $"{_section}.Create";
    public const string Update = $"{_section}.Update";
    public const string Delete = $"{_section}.Delete";
}

public static class CreditTypesMessages
{
    public const string SectionName = "CreditTypes";

    public const string NotExists = "NotExists";
    public const string NameAlreadyExists = "NameAlreadyExists";
    public const string HasActiveCreditApplications = "HasActiveCreditApplications";
}
