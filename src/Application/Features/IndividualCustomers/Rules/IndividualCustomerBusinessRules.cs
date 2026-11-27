using Application.Features.IndividualCustomers.Constants;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;

namespace Application.Features.IndividualCustomers.Rules;

public class IndividualCustomerBusinessRules : BaseBusinessRules
{
    private readonly IIndividualCustomerRepository _individualCustomerRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ICreditApplicationRepository _creditApplicationRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILocalizationService _localizationService;

    public IndividualCustomerBusinessRules(
        IIndividualCustomerRepository individualCustomerRepository,
        ICustomerRepository customerRepository,
        ICreditApplicationRepository creditApplicationRepository,
        IUserRepository userRepository,
        ILocalizationService localizationService
    )
    {
        _individualCustomerRepository = individualCustomerRepository;
        _customerRepository = customerRepository;
        _creditApplicationRepository = creditApplicationRepository;
        _userRepository = userRepository;
        _localizationService = localizationService;
    }

    private async Task ThrowBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, IndividualCustomersMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task IndividualCustomerShouldExistWhenSelected(IndividualCustomer? customer)
    {
        if (customer is null)
            await ThrowBusinessException(IndividualCustomersMessages.NotExists);
    }

    public async Task NationalIdentityShouldNotExistWhenCreating(string nationalIdentity)
    {
        bool exists = await _individualCustomerRepository.AnyAsync(predicate: c => c.NationalIdentity == nationalIdentity);
        if (exists)
            await ThrowBusinessException(IndividualCustomersMessages.NationalIdentityAlreadyExists);
    }

    public async Task NationalIdentityShouldNotExistWhenUpdating(Guid id, string nationalIdentity)
    {
        bool exists = await _individualCustomerRepository.AnyAsync(predicate: c =>
            c.Id != id && c.NationalIdentity == nationalIdentity
        );
        if (exists)
            await ThrowBusinessException(IndividualCustomersMessages.NationalIdentityAlreadyExists);
    }

    public async Task EmailShouldNotExistWhenCreating(string email)
    {
        string normalized = email.Trim().ToLowerInvariant();
        bool exists = await _customerRepository.AnyAsync(predicate: c => c.Email == normalized);
        if (exists)
            await ThrowBusinessException(IndividualCustomersMessages.EmailAlreadyExists);
    }

    public async Task EmailShouldNotExistWhenUpdating(Guid id, string email)
    {
        string normalized = email.Trim().ToLowerInvariant();
        bool exists = await _customerRepository.AnyAsync(predicate: c => c.Id != id && c.Email == normalized);
        if (exists)
            await ThrowBusinessException(IndividualCustomersMessages.EmailAlreadyExists);
    }

    public async Task CustomerMustBeAtLeast18YearsOld(DateOnly dateOfBirth)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly minimumBirthDate = today.AddYears(-18);
        if (dateOfBirth > minimumBirthDate)
            await ThrowBusinessException(IndividualCustomersMessages.CustomerMustBeAdult);
    }

    public async Task LinkedUserShouldExistAndNotBeAssignedToAnotherCustomer(Guid? userId)
    {
        if (!userId.HasValue)
            return;

        bool userExists = await _userRepository.AnyAsync(predicate: u => u.Id == userId.Value);
        if (!userExists)
            await ThrowBusinessException(IndividualCustomersMessages.LinkedUserNotExists);

        bool alreadyLinked = await _customerRepository.AnyAsync(predicate: c => c.UserId == userId.Value);
        if (alreadyLinked)
            await ThrowBusinessException(IndividualCustomersMessages.UserAlreadyLinkedToAnotherCustomer);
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
            await ThrowBusinessException(IndividualCustomersMessages.HasActiveCreditApplications);
    }
}
