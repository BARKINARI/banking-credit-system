using Application.Features.CreditApplications.Constants;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;

namespace Application.Features.CreditApplications.Rules;

public class CreditApplicationBusinessRules : BaseBusinessRules
{
    private const decimal MaxInstallmentToIncomeRatio = 0.50m;

    private readonly ICreditApplicationRepository _creditApplicationRepository;
    private readonly ILocalizationService _localizationService;

    public CreditApplicationBusinessRules(
        ICreditApplicationRepository creditApplicationRepository,
        ILocalizationService localizationService
    )
    {
        _creditApplicationRepository = creditApplicationRepository;
        _localizationService = localizationService;
    }

    private async Task ThrowBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CreditApplicationsMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CreditApplicationShouldExistWhenSelected(CreditApplication? application)
    {
        if (application is null)
            await ThrowBusinessException(CreditApplicationsMessages.NotExists);
    }

    public async Task CustomerShouldExistAndBeActive(Customer? customer)
    {
        if (customer is null)
            await ThrowBusinessException(CreditApplicationsMessages.CustomerNotExists);
        if (!customer!.IsActive)
            await ThrowBusinessException(CreditApplicationsMessages.CustomerNotActive);
    }

    public async Task CreditTypeShouldExistAndBeActive(CreditType? creditType)
    {
        if (creditType is null)
            await ThrowBusinessException(CreditApplicationsMessages.CreditTypeNotExists);
        if (!creditType!.IsActive)
            await ThrowBusinessException(CreditApplicationsMessages.CreditTypeNotActive);
    }

    public async Task CustomerTypeShouldMatchCreditType(Customer customer, CreditType creditType)
    {
        CustomerType actualCustomerType = customer switch
        {
            IndividualCustomer => CustomerType.Individual,
            CorporateCustomer => CustomerType.Corporate,
            _ => throw new InvalidOperationException($"Unsupported customer type: {customer.GetType().Name}")
        };

        if (actualCustomerType != creditType.CustomerType)
            await ThrowBusinessException(CreditApplicationsMessages.CustomerTypeMismatch);
    }

    public async Task RequestedAmountShouldBeWithinLimits(decimal requestedAmount, CreditType creditType)
    {
        if (requestedAmount < creditType.MinAmount || requestedAmount > creditType.MaxAmount)
            await ThrowBusinessException(CreditApplicationsMessages.AmountOutOfRange);
    }

    public async Task RequestedTermShouldBeWithinLimits(int requestedTermMonths, CreditType creditType)
    {
        if (requestedTermMonths < creditType.MinTermMonths || requestedTermMonths > creditType.MaxTermMonths)
            await ThrowBusinessException(CreditApplicationsMessages.TermOutOfRange);
    }

    public async Task CustomerCreditScoreShouldMeetMinimum(Customer customer, CreditType creditType)
    {
        if (customer.CreditScore < creditType.MinCreditScore)
            await ThrowBusinessException(CreditApplicationsMessages.InsufficientCreditScore);
    }

    public async Task CustomerShouldNotHavePendingApplicationForSameCreditType(Guid customerId, Guid creditTypeId)
    {
        bool exists = await _creditApplicationRepository.AnyAsync(predicate: ca =>
            ca.CustomerId == customerId
            && ca.CreditTypeId == creditTypeId
            && (ca.Status == CreditApplicationStatus.Pending || ca.Status == CreditApplicationStatus.UnderReview)
        );
        if (exists)
            await ThrowBusinessException(CreditApplicationsMessages.PendingApplicationAlreadyExists);
    }

    public async Task InstallmentShouldNotExceedIndividualIncomeRatio(Customer customer, decimal monthlyInstallment)
    {
        if (customer is IndividualCustomer individualCustomer)
        {
            if (individualCustomer.MonthlyIncome <= 0 || monthlyInstallment > individualCustomer.MonthlyIncome * MaxInstallmentToIncomeRatio)
                await ThrowBusinessException(CreditApplicationsMessages.MonthlyInstallmentExceedsIncomeRatio);
        }
    }

    public async Task ApplicationShouldBeApprovable(CreditApplication application)
    {
        if (application.Status is not (CreditApplicationStatus.Pending or CreditApplicationStatus.UnderReview))
            await ThrowBusinessException(CreditApplicationsMessages.InvalidStatusForApproval);
    }

    public async Task ApplicationShouldBeRejectable(CreditApplication application)
    {
        if (application.Status is not (CreditApplicationStatus.Pending or CreditApplicationStatus.UnderReview))
            await ThrowBusinessException(CreditApplicationsMessages.InvalidStatusForRejection);
    }

    public async Task ApplicationShouldBeCancellable(CreditApplication application)
    {
        if (application.Status is not CreditApplicationStatus.Pending)
            await ThrowBusinessException(CreditApplicationsMessages.InvalidStatusForCancellation);
    }
}
