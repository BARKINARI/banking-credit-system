using Application.Features.IndividualCustomers.Constants;
using Application.Features.IndividualCustomers.Mappers;
using Application.Features.IndividualCustomers.Rules;
using Application.Services.CreditScoringService;
using Application.Services.Repositories;
using Domain.Entities;
using FluentValidation;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.IndividualCustomers.Commands.Create;

public class CreateIndividualCustomerCommand
    : IRequest<CreatedIndividualCustomerResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid? UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NationalIdentity { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public decimal MonthlyIncome { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public string[] Roles =>
        [
            IndividualCustomersOperationClaims.Admin,
            IndividualCustomersOperationClaims.Write,
            IndividualCustomersOperationClaims.Create
        ];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetIndividualCustomers"];

    public class CreateIndividualCustomerCommandHandler
        : IRequestHandler<CreateIndividualCustomerCommand, CreatedIndividualCustomerResponse>
    {
        private readonly IIndividualCustomerRepository _repository;
        private readonly IndividualCustomerBusinessRules _businessRules;
        private readonly ICreditScoringService _creditScoringService;

        public CreateIndividualCustomerCommandHandler(
            IIndividualCustomerRepository repository,
            IndividualCustomerBusinessRules businessRules,
            ICreditScoringService creditScoringService
        )
        {
            _repository = repository;
            _businessRules = businessRules;
            _creditScoringService = creditScoringService;
        }

        public async Task<CreatedIndividualCustomerResponse> Handle(
            CreateIndividualCustomerCommand request,
            CancellationToken cancellationToken
        )
        {
            string normalizedEmail = request.Email.Trim().ToLowerInvariant();
            await _businessRules.NationalIdentityShouldNotExistWhenCreating(request.NationalIdentity);
            await _businessRules.EmailShouldNotExistWhenCreating(normalizedEmail);
            await _businessRules.CustomerMustBeAtLeast18YearsOld(request.DateOfBirth);
            await _businessRules.LinkedUserShouldExistAndNotBeAssignedToAnotherCustomer(request.UserId);

            IndividualCustomer entity = IndividualCustomerMapper.ToEntity(request);
            entity.Email = normalizedEmail;
            entity.CustomerNumber = $"IND-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            entity.CreditScore = await _creditScoringService.CalculateIndividualCreditScoreAsync(
                request.NationalIdentity,
                request.MonthlyIncome,
                request.DateOfBirth,
                cancellationToken
            );
            entity.IsActive = true;

            await _repository.AddAsync(entity);

            return IndividualCustomerMapper.ToCreatedResponse(entity);
        }
    }
}

public class CreateIndividualCustomerCommandValidator : AbstractValidator<CreateIndividualCustomerCommand>
{
    public CreateIndividualCustomerCommandValidator()
    {
        RuleFor(c => c.FirstName).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(c => c.LastName).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(c => c.NationalIdentity).NotEmpty().Length(11).Matches("^[1-9][0-9]{10}$");
        RuleFor(c => c.MonthlyIncome).GreaterThanOrEqualTo(0);
        RuleFor(c => c.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(c => c.Address).NotEmpty().MaximumLength(500);
    }
}

public class CreatedIndividualCustomerResponse : IResponse
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NationalIdentity { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}
