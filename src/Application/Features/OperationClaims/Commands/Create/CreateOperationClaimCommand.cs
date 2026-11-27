using Application.Features.OperationClaims.Constants;
using Application.Features.OperationClaims.Mappers;
using Application.Features.OperationClaims.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using FluentValidation;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.OperationClaims.Commands.Create;

public class CreateOperationClaimCommand : IRequest<CreatedOperationClaimResponse>, ISecuredRequest
{
    public string Name { get; set; } = string.Empty;

    public string[] Roles => [OperationClaimsOperationClaims.Admin, OperationClaimsOperationClaims.Create];

    public class CreateOperationClaimCommandHandler
        : IRequestHandler<CreateOperationClaimCommand, CreatedOperationClaimResponse>
    {
        private readonly IOperationClaimRepository _operationClaimRepository;
        private readonly OperationClaimBusinessRules _businessRules;

        public CreateOperationClaimCommandHandler(
            IOperationClaimRepository operationClaimRepository,
            OperationClaimBusinessRules businessRules
        )
        {
            _operationClaimRepository = operationClaimRepository;
            _businessRules = businessRules;
        }

        public async Task<CreatedOperationClaimResponse> Handle(
            CreateOperationClaimCommand request,
            CancellationToken cancellationToken
        )
        {
            await _businessRules.OperationClaimNameShouldNotExistWhenCreating(request.Name);

            OperationClaim entity = OperationClaimMapper.ToEntity(request);
            await _operationClaimRepository.AddAsync(entity);

            return OperationClaimMapper.ToCreatedResponse(entity);
        }
    }
}

public class CreateOperationClaimCommandValidator : AbstractValidator<CreateOperationClaimCommand>
{
    public CreateOperationClaimCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MinimumLength(2).MaximumLength(150);
    }
}

public class CreatedOperationClaimResponse : IResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
