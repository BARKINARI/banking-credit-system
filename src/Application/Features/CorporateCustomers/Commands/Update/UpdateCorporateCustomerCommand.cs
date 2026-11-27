using Application.Features.CorporateCustomers.Constants;
using Application.Features.CorporateCustomers.Mappers;
using Application.Features.CorporateCustomers.Rules;
using Application.Services.CreditScoringService;
using Application.Services.Repositories;
using Domain.Entities;
using FluentValidation;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CorporateCustomers.Commands.Update;

public class UpdateCorporateCustomerCommand
    : IRequest<UpdatedCorporateCustomerResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string TaxOffice { get; set; } = string.Empty;
    public string AuthorizedPersonName { get; set; } = string.Empty;
    public DateOnly FoundationDate { get; set; }
    public decimal AnnualRevenue { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public string[] Roles =>
        [
            CorporateCustomersOperationClaims.Admin,
            CorporateCustomersOperationClaims.Write,
            CorporateCustomersOperationClaims.Update
        ];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCorporateCustomers"];

    public class UpdateCorporateCustomerCommandHandler
        : IRequestHandler<UpdateCorporateCustomerCommand, UpdatedCorporateCustomerResponse>
    {
        private readonly ICorporateCustomerRepository _repository;
        private readonly CorporateCustomerBusinessRules _businessRules;
        private readonly ICreditScoringService _creditScoringService;

        public UpdateCorporateCustomerCommandHandler(
            ICorporateCustomerRepository repository,
            CorporateCustomerBusinessRules businessRules,
            ICreditScoringService creditScoringService
        )
        {
            _repository = repository;
            _businessRules = businessRules;
            _creditScoringService = creditScoringService;
        }

        public async Task<UpdatedCorporateCustomerResponse> Handle(
            UpdateCorporateCustomerCommand request,
            CancellationToken cancellationToken
        )
        {
            CorporateCustomer? entity = await _repository.GetAsync(
                predicate: c => c.Id == request.Id,
                cancellationToken: cancellationToken
            );
            string normalizedEmail = request.Email.Trim().ToLowerInvariant();
            await _businessRules.CorporateCustomerShouldExistWhenSelected(entity);
            await _businessRules.TaxNumberShouldNotExistWhenUpdating(request.Id, request.TaxNumber);
            await _businessRules.EmailShouldNotExistWhenUpdating(request.Id, normalizedEmail);

            CorporateCustomerMapper.UpdateEntity(request, entity!);
            entity!.Email = normalizedEmail;
            entity.CreditScore = await _creditScoringService.CalculateCorporateCreditScoreAsync(
                entity.TaxNumber,
                entity.AnnualRevenue,
                entity.FoundationDate,
                cancellationToken
            );
            await _repository.UpdateAsync(entity);

            return CorporateCustomerMapper.ToUpdatedResponse(entity);
        }
    }
}

public class UpdateCorporateCustomerCommandValidator : AbstractValidator<UpdateCorporateCustomerCommand>
{
    public UpdateCorporateCustomerCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CompanyName).NotEmpty().MinimumLength(2).MaximumLength(200);
        RuleFor(c => c.TaxNumber).NotEmpty().Length(10).Matches("^[0-9]{10}$");
        RuleFor(c => c.TaxOffice).NotEmpty().MaximumLength(150);
        RuleFor(c => c.AuthorizedPersonName).NotEmpty().MaximumLength(150);
        RuleFor(c => c.FoundationDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow));
        RuleFor(c => c.AnnualRevenue).GreaterThanOrEqualTo(0);
        RuleFor(c => c.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(c => c.Address).NotEmpty().MaximumLength(500);
    }
}

public class UpdatedCorporateCustomerResponse : IResponse
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal AnnualRevenue { get; set; }
    public bool IsActive { get; set; }
}
