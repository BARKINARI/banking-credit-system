using Application.Features.UserOperationClaims.Constants;
using Application.Features.UserOperationClaims.Mappers;
using Application.Features.UserOperationClaims.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using FluentValidation;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.UserOperationClaims.Commands.Create;

public class CreateUserOperationClaimCommand : IRequest<CreatedUserOperationClaimResponse>, ISecuredRequest
{
    public Guid UserId { get; set; }
    public int OperationClaimId { get; set; }

    public string[] Roles => [UserOperationClaimsOperationClaims.Admin, UserOperationClaimsOperationClaims.Create];

    public class CreateUserOperationClaimCommandHandler
        : IRequestHandler<CreateUserOperationClaimCommand, CreatedUserOperationClaimResponse>
    {
        private readonly IUserOperationClaimRepository _repository;
        private readonly UserOperationClaimBusinessRules _businessRules;

        public CreateUserOperationClaimCommandHandler(
            IUserOperationClaimRepository repository,
            UserOperationClaimBusinessRules businessRules
        )
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<CreatedUserOperationClaimResponse> Handle(
            CreateUserOperationClaimCommand request,
            CancellationToken cancellationToken
        )
        {
            await _businessRules.UserShouldExistWhenAssigningClaim(request.UserId);
            await _businessRules.OperationClaimShouldExistWhenAssigningClaim(request.OperationClaimId);
            await _businessRules.UserShouldNotHaveOperationClaimAlready(request.UserId, request.OperationClaimId);

            UserOperationClaim entity = UserOperationClaimMapper.ToEntity(request);
            await _repository.AddAsync(entity);

            return UserOperationClaimMapper.ToCreatedResponse(entity);
        }
    }
}

public class CreateUserOperationClaimCommandValidator : AbstractValidator<CreateUserOperationClaimCommand>
{
    public CreateUserOperationClaimCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
        RuleFor(c => c.OperationClaimId).GreaterThan(0);
    }
}

public class CreatedUserOperationClaimResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int OperationClaimId { get; set; }
}
