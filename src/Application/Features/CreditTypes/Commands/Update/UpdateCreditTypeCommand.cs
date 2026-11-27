using Application.Features.CreditTypes.Constants;
using Application.Features.CreditTypes.Mappers;
using Application.Features.CreditTypes.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CreditTypes.Commands.Update;

public class UpdateCreditTypeCommand
    : IRequest<UpdatedCreditTypeResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public int MinCreditScore { get; set; }
    public bool IsActive { get; set; } = true;

    public string[] Roles =>
        [CreditTypesOperationClaims.Admin, CreditTypesOperationClaims.Write, CreditTypesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCreditTypes"];

    public class UpdateCreditTypeCommandHandler : IRequestHandler<UpdateCreditTypeCommand, UpdatedCreditTypeResponse>
    {
        private readonly ICreditTypeRepository _repository;
        private readonly CreditTypeBusinessRules _businessRules;

        public UpdateCreditTypeCommandHandler(ICreditTypeRepository repository, CreditTypeBusinessRules businessRules)
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<UpdatedCreditTypeResponse> Handle(
            UpdateCreditTypeCommand request,
            CancellationToken cancellationToken
        )
        {
            CreditType? entity = await _repository.GetAsync(
                predicate: ct => ct.Id == request.Id,
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditTypeShouldExistWhenSelected(entity);
            await _businessRules.CreditTypeNameShouldNotExistWhenUpdating(request.Id, request.Name);

            CreditTypeMapper.UpdateEntity(request, entity!);
            await _repository.UpdateAsync(entity!);

            return CreditTypeMapper.ToUpdatedResponse(entity!);
        }
    }
}

public class UpdateCreditTypeCommandValidator : AbstractValidator<UpdateCreditTypeCommand>
{
    public UpdateCreditTypeCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Name).NotEmpty().MinimumLength(3).MaximumLength(150);
        RuleFor(c => c.Description).NotEmpty().MaximumLength(500);
        RuleFor(c => c.CustomerType).IsInEnum();
        RuleFor(c => c.MinAmount).GreaterThan(0);
        RuleFor(c => c.MaxAmount).GreaterThanOrEqualTo(c => c.MinAmount);
        RuleFor(c => c.MinTermMonths).GreaterThan(0);
        RuleFor(c => c.MaxTermMonths).GreaterThanOrEqualTo(c => c.MinTermMonths);
        RuleFor(c => c.BaseInterestRate).GreaterThan(0).LessThanOrEqualTo(100);
        RuleFor(c => c.MinCreditScore).InclusiveBetween(0, 1900);
    }
}

public class UpdatedCreditTypeResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public int MinCreditScore { get; set; }
    public bool IsActive { get; set; }
}
