using Application.Features.UserOperationClaims.Constants;
using Application.Features.UserOperationClaims.Mappers;
using Application.Features.UserOperationClaims.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.UserOperationClaims.Commands.Delete;

public class DeleteUserOperationClaimCommand : IRequest<DeletedUserOperationClaimResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [UserOperationClaimsOperationClaims.Admin, UserOperationClaimsOperationClaims.Delete];

    public class DeleteUserOperationClaimCommandHandler
        : IRequestHandler<DeleteUserOperationClaimCommand, DeletedUserOperationClaimResponse>
    {
        private readonly IUserOperationClaimRepository _repository;
        private readonly UserOperationClaimBusinessRules _businessRules;

        public DeleteUserOperationClaimCommandHandler(
            IUserOperationClaimRepository repository,
            UserOperationClaimBusinessRules businessRules
        )
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<DeletedUserOperationClaimResponse> Handle(
            DeleteUserOperationClaimCommand request,
            CancellationToken cancellationToken
        )
        {
            UserOperationClaim? entity = await _repository.GetAsync(
                predicate: uoc => uoc.Id == request.Id,
                cancellationToken: cancellationToken
            );
            await _businessRules.UserOperationClaimShouldExistWhenSelected(entity);

            await _repository.DeleteAsync(entity!);

            return UserOperationClaimMapper.ToDeletedResponse(entity!);
        }
    }
}

public class DeletedUserOperationClaimResponse : IResponse
{
    public Guid Id { get; set; }
}
