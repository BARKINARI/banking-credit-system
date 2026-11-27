using Application.Features.UserOperationClaims.Constants;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;

namespace Application.Features.UserOperationClaims.Rules;

public class UserOperationClaimBusinessRules : BaseBusinessRules
{
    private readonly IUserOperationClaimRepository _userOperationClaimRepository;
    private readonly IUserRepository _userRepository;
    private readonly IOperationClaimRepository _operationClaimRepository;
    private readonly ILocalizationService _localizationService;

    public UserOperationClaimBusinessRules(
        IUserOperationClaimRepository userOperationClaimRepository,
        IUserRepository userRepository,
        IOperationClaimRepository operationClaimRepository,
        ILocalizationService localizationService
    )
    {
        _userOperationClaimRepository = userOperationClaimRepository;
        _userRepository = userRepository;
        _operationClaimRepository = operationClaimRepository;
        _localizationService = localizationService;
    }

    private async Task ThrowBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, UserOperationClaimsMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task UserOperationClaimShouldExistWhenSelected(UserOperationClaim? userOperationClaim)
    {
        if (userOperationClaim is null)
            await ThrowBusinessException(UserOperationClaimsMessages.NotExists);
    }

    public async Task UserShouldExistWhenAssigningClaim(Guid userId)
    {
        bool exists = await _userRepository.AnyAsync(predicate: u => u.Id == userId);
        if (!exists)
            await ThrowBusinessException(UserOperationClaimsMessages.UserNotExists);
    }

    public async Task OperationClaimShouldExistWhenAssigningClaim(int operationClaimId)
    {
        bool exists = await _operationClaimRepository.AnyAsync(predicate: oc => oc.Id == operationClaimId);
        if (!exists)
            await ThrowBusinessException(UserOperationClaimsMessages.OperationClaimNotExists);
    }

    public async Task UserShouldNotHaveOperationClaimAlready(Guid userId, int operationClaimId)
    {
        bool exists = await _userOperationClaimRepository.AnyAsync(predicate: uoc =>
            uoc.UserId == userId && uoc.OperationClaimId == operationClaimId
        );
        if (exists)
            await ThrowBusinessException(UserOperationClaimsMessages.AlreadyExists);
    }
}
