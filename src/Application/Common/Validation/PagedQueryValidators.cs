using Application.Features.CorporateCustomers.Queries.GetList;
using Application.Features.CorporateCustomers.Queries.GetListByDynamic;
using Application.Features.CreditApplications.Queries.GetList;
using Application.Features.CreditApplications.Queries.GetListByDynamic;
using Application.Features.CreditTypes.Queries.GetList;
using Application.Features.CreditTypes.Queries.GetListByDynamic;
using Application.Features.IndividualCustomers.Queries.GetList;
using Application.Features.IndividualCustomers.Queries.GetListByDynamic;
using Application.Features.OperationClaims.Queries.GetList;
using Application.Features.UserOperationClaims.Queries.GetList;
using Application.Features.Users.Queries.GetList;
using FluentValidation;
using NArchitecture.Core.Application.Requests;

namespace Application.Common.Validation;

public sealed class PageRequestValidator : AbstractValidator<PageRequest>
{
    public const int MaxPageSize = 100;

    public PageRequestValidator()
    {
        RuleFor(p => p.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(p => p.PageSize).InclusiveBetween(1, MaxPageSize);
    }
}

public sealed class GetListUserQueryValidator : AbstractValidator<GetListUserQuery>
{
    public GetListUserQueryValidator() => RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListOperationClaimQueryValidator : AbstractValidator<GetListOperationClaimQuery>
{
    public GetListOperationClaimQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListUserOperationClaimQueryValidator : AbstractValidator<GetListUserOperationClaimQuery>
{
    public GetListUserOperationClaimQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListIndividualCustomerQueryValidator : AbstractValidator<GetListIndividualCustomerQuery>
{
    public GetListIndividualCustomerQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListByDynamicIndividualCustomerQueryValidator
    : AbstractValidator<GetListByDynamicIndividualCustomerQuery>
{
    public GetListByDynamicIndividualCustomerQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListCorporateCustomerQueryValidator : AbstractValidator<GetListCorporateCustomerQuery>
{
    public GetListCorporateCustomerQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListByDynamicCorporateCustomerQueryValidator
    : AbstractValidator<GetListByDynamicCorporateCustomerQuery>
{
    public GetListByDynamicCorporateCustomerQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListCreditTypeQueryValidator : AbstractValidator<GetListCreditTypeQuery>
{
    public GetListCreditTypeQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListByDynamicCreditTypeQueryValidator : AbstractValidator<GetListByDynamicCreditTypeQuery>
{
    public GetListByDynamicCreditTypeQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListCreditApplicationQueryValidator : AbstractValidator<GetListCreditApplicationQuery>
{
    public GetListCreditApplicationQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}

public sealed class GetListByDynamicCreditApplicationQueryValidator
    : AbstractValidator<GetListByDynamicCreditApplicationQuery>
{
    public GetListByDynamicCreditApplicationQueryValidator() =>
        RuleFor(q => q.PageRequest).NotNull().SetValidator(new PageRequestValidator());
}
