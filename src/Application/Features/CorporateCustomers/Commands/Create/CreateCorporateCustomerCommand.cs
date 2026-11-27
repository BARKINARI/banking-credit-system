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

namespace Application.Features.CorporateCustomers.Commands.Create;

public class CreateCorporateCustomerCommand
    : IRequest<CreatedCorporateCustomerResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid? UserId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string TaxOffice { get; set; } = string.Empty;
    public string AuthorizedPersonName { get; set; } = string.Empty;
    public DateOnly FoundationDate { get; set; }
    public decimal AnnualRevenue { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public string[] Roles =>
        [
            CorporateCustomersOperationClaims.Admin,
            CorporateCustomersOperationClaims.Write,
            CorporateCustomersOperationClaims.Create
        ];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCorporateCustomers"];

    public class CreateCorporateCustomerCommandHandler
        : IRequestHandler<CreateCorporateCustomerCommand, CreatedCorporateCustomerResponse>
    {
        private readonly ICorporateCustomerRepository _repository;
        private readonly CorporateCustomerBusinessRules _businessRules;
        private readonly ICreditScoringService _creditScoringService;

        public CreateCorporateCustomerCommandHandler(
            ICorporateCustomerRepository repository,
            CorporateCustomerBusinessRules businessRules,
            ICreditScoringService creditScoringService
        )
        {
            _repository = repository;
            _businessRules = businessRules;
            _creditScoringService = creditScoringService;
        }

        public async Task<CreatedCorporateCustomerResponse> Handle(
            CreateCorporateCustomerCommand request,
            CancellationToken cancellationToken
        )
        {
            string normalizedEmail = request.Email.Trim().ToLowerInvariant();
            await _businessRules.TaxNumberShouldNotExistWhenCreating(request.TaxNumber);
            await _businessRules.EmailShouldNotExistWhenCreating(normalizedEmail);
            await _businessRules.LinkedUserShouldExistAndNotBeAssignedToAnotherCustomer(request.UserId);

            CorporateCustomer entity = CorporateCustomerMapper.ToEntity(request);
            entity.Email = normalizedEmail;
            entity.CustomerNumber = $"CORP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            entity.CreditScore = await _creditScoringService.CalculateCorporateCreditScoreAsync(
                request.TaxNumber,
                request.AnnualRevenue,
                request.FoundationDate,
                cancellationToken
            );
            entity.IsActive = true;

            await _repository.AddAsync(entity);

            return CorporateCustomerMapper.ToCreatedResponse(entity);
        }
    }
}

public class CreateCorporateCustomerCommandValidator : AbstractValidator<CreateCorporateCustomerCommand>
{
    public CreateCorporateCustomerCommandValidator()
    {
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

public class CreatedCorporateCustomerResponse : IResponse
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}
