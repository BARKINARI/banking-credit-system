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

namespace Application.Features.CreditTypes.Commands.Create;

public class CreateCreditTypeCommand
    : IRequest<CreatedCreditTypeResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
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
        [CreditTypesOperationClaims.Admin, CreditTypesOperationClaims.Write, CreditTypesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCreditTypes"];

    public class CreateCreditTypeCommandHandler : IRequestHandler<CreateCreditTypeCommand, CreatedCreditTypeResponse>
    {
        private readonly ICreditTypeRepository _repository;
        private readonly CreditTypeBusinessRules _businessRules;

        public CreateCreditTypeCommandHandler(ICreditTypeRepository repository, CreditTypeBusinessRules businessRules)
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<CreatedCreditTypeResponse> Handle(
            CreateCreditTypeCommand request,
            CancellationToken cancellationToken
        )
        {
            await _businessRules.CreditTypeNameShouldNotExistWhenCreating(request.Name);

            CreditType entity = CreditTypeMapper.ToEntity(request);
            await _repository.AddAsync(entity);

            return CreditTypeMapper.ToCreatedResponse(entity);
        }
    }
}

public class CreateCreditTypeCommandValidator : AbstractValidator<CreateCreditTypeCommand>
{
    public CreateCreditTypeCommandValidator()
    {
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

public class CreatedCreditTypeResponse : IResponse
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
