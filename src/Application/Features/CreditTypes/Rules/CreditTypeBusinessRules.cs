using Application.Features.CreditTypes.Constants;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;

namespace Application.Features.CreditTypes.Rules;

public class CreditTypeBusinessRules : BaseBusinessRules
{
    private readonly ICreditTypeRepository _repository;
    private readonly ICreditApplicationRepository _creditApplicationRepository;
    private readonly ILocalizationService _localizationService;

    public CreditTypeBusinessRules(
        ICreditTypeRepository repository,
        ICreditApplicationRepository creditApplicationRepository,
        ILocalizationService localizationService
    )
    {
        _repository = repository;
        _creditApplicationRepository = creditApplicationRepository;
        _localizationService = localizationService;
    }

    private async Task ThrowBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CreditTypesMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CreditTypeShouldExistWhenSelected(CreditType? creditType)
    {
        if (creditType is null)
            await ThrowBusinessException(CreditTypesMessages.NotExists);
    }

    public async Task CreditTypeNameShouldNotExistWhenCreating(string name)
    {
        bool exists = await _repository.AnyAsync(predicate: ct => ct.Name == name);
        if (exists)
            await ThrowBusinessException(CreditTypesMessages.NameAlreadyExists);
    }

    public async Task CreditTypeNameShouldNotExistWhenUpdating(Guid id, string name)
    {
        bool exists = await _repository.AnyAsync(predicate: ct => ct.Id != id && ct.Name == name);
        if (exists)
            await ThrowBusinessException(CreditTypesMessages.NameAlreadyExists);
    }

    public async Task CreditTypeShouldNotHaveActiveApplications(Guid creditTypeId)
    {
        bool hasActive = await _creditApplicationRepository.AnyAsync(predicate: ca =>
            ca.CreditTypeId == creditTypeId
            && (
                ca.Status == CreditApplicationStatus.Pending
                || ca.Status == CreditApplicationStatus.UnderReview
                || ca.Status == CreditApplicationStatus.Approved
            )
        );
        if (hasActive)
            await ThrowBusinessException(CreditTypesMessages.HasActiveCreditApplications);
    }
}
