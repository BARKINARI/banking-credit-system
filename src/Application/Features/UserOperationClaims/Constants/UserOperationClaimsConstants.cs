namespace Application.Features.UserOperationClaims.Constants;

public static class UserOperationClaimsOperationClaims
{
    private const string _section = "UserOperationClaims";

    public const string Admin = $"{_section}.Admin";
    public const string Read = $"{_section}.Read";
    public const string Write = $"{_section}.Write";
    public const string Create = $"{_section}.Create";
    public const string Delete = $"{_section}.Delete";
}

public static class UserOperationClaimsMessages
{
    public const string SectionName = "UserOperationClaims";

    public const string NotExists = "NotExists";
    public const string AlreadyExists = "AlreadyExists";
    public const string UserNotExists = "UserNotExists";
    public const string OperationClaimNotExists = "OperationClaimNotExists";
}
