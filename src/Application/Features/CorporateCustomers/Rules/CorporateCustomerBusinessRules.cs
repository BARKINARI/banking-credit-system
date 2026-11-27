using Application.Features.CorporateCustomers.Constants;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;

namespace Application.Features.CorporateCustomers.Rules;

public class CorporateCustomerBusinessRules : BaseBusinessRules
{
    private readonly ICorporateCustomerRepository _corporateCustomerRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ICreditApplicationRepository _creditApplicationRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILocalizationService _localizationService;

    public CorporateCustomerBusinessRules(
        ICorporateCustomerRepository corporateCustomerRepository,
        ICustomerRepository customerRepository,
        ICreditApplicationRepository creditApplicationRepository,
        IUserRepository userRepository,
        ILocalizationService localizationService
    )
    {
        _corporateCustomerRepository = corporateCustomerRepository;
        _customerRepository = customerRepository;
        _creditApplicationRepository = creditApplicationRepository;
        _userRepository = userRepository;
        _localizationService = localizationService;
    }

    private async Task ThrowBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CorporateCustomersMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CorporateCustomerShouldExistWhenSelected(CorporateCustomer? customer)
    {
        if (customer is null)
            await ThrowBusinessException(CorporateCustomersMessages.NotExists);
    }

    public async Task TaxNumberShouldNotExistWhenCreating(string taxNumber)
    {
        bool exists = await _corporateCustomerRepository.AnyAsync(predicate: c => c.TaxNumber == taxNumber);
        if (exists)
            await ThrowBusinessException(CorporateCustomersMessages.TaxNumberAlreadyExists);
    }

    public async Task TaxNumberShouldNotExistWhenUpdating(Guid id, string taxNumber)
    {
        bool exists = await _corporateCustomerRepository.AnyAsync(predicate: c => c.Id != id && c.TaxNumber == taxNumber);
        if (exists)
            await ThrowBusinessException(CorporateCustomersMessages.TaxNumberAlreadyExists);
    }

    public async Task EmailShouldNotExistWhenCreating(string email)
    {
        string normalized = email.Trim().ToLowerInvariant();
        bool exists = await _customerRepository.AnyAsync(predicate: c => c.Email == normalized);
        if (exists)
            await ThrowBusinessException(CorporateCustomersMessages.EmailAlreadyExists);
    }

    public async Task EmailShouldNotExistWhenUpdating(Guid id, string email)
    {
        string normalized = email.Trim().ToLowerInvariant();
        bool exists = await _customerRepository.AnyAsync(predicate: c => c.Id != id && c.Email == normalized);
        if (exists)
            await ThrowBusinessException(CorporateCustomersMessages.EmailAlreadyExists);
    }

    public async Task LinkedUserShouldExistAndNotBeAssignedToAnotherCustomer(Guid? userId)
    {
        if (!userId.HasValue)
            return;

        bool userExists = await _userRepository.AnyAsync(predicate: u => u.Id == userId.Value);
        if (!userExists)
            await ThrowBusinessException(CorporateCustomersMessages.LinkedUserNotExists);

        bool alreadyLinked = await _customerRepository.AnyAsync(predicate: c => c.UserId == userId.Value);
        if (alreadyLinked)
            await ThrowBusinessException(CorporateCustomersMessages.UserAlreadyLinkedToAnotherCustomer);
    }

    public async Task CustomerShouldNotHaveActiveCreditApplications(Guid customerId)
    {
        bool hasActive = await _creditApplicationRepository.AnyAsync(predicate: ca =>
            ca.CustomerId == customerId
            && (
                ca.Status == CreditApplicationStatus.Pending
                || ca.Status == CreditApplicationStatus.UnderReview
                || ca.Status == CreditApplicationStatus.Approved
            )
        );
        if (hasActive)
            await ThrowBusinessException(CorporateCustomersMessages.HasActiveCreditApplications);
    }
}
