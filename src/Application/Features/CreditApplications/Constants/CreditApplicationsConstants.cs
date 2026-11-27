namespace Application.Features.CreditApplications.Constants;

public static class CreditApplicationsOperationClaims
{
    private const string _section = "CreditApplications";

    public const string Admin = $"{_section}.Admin";
    public const string Read = $"{_section}.Read";
    public const string Write = $"{_section}.Write";
    public const string Create = $"{_section}.Create";
    public const string Approve = $"{_section}.Approve";
    public const string Reject = $"{_section}.Reject";
    public const string Cancel = $"{_section}.Cancel";
}

public static class CreditApplicationsMessages
{
    public const string SectionName = "CreditApplications";

    public const string NotExists = "NotExists";
    public const string CustomerNotExists = "CustomerNotExists";
    public const string CustomerNotActive = "CustomerNotActive";
    public const string CreditTypeNotExists = "CreditTypeNotExists";
    public const string CreditTypeNotActive = "CreditTypeNotActive";
    public const string CustomerTypeMismatch = "CustomerTypeMismatch";
    public const string AmountOutOfRange = "AmountOutOfRange";
    public const string TermOutOfRange = "TermOutOfRange";
    public const string InsufficientCreditScore = "InsufficientCreditScore";
    public const string PendingApplicationAlreadyExists = "PendingApplicationAlreadyExists";
    public const string MonthlyInstallmentExceedsIncomeRatio = "MonthlyInstallmentExceedsIncomeRatio";
    public const string InvalidStatusForApproval = "InvalidStatusForApproval";
    public const string InvalidStatusForRejection = "InvalidStatusForRejection";
    public const string InvalidStatusForCancellation = "InvalidStatusForCancellation";
}
