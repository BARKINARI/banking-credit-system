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

namespace Application.Features.IndividualCustomers.Commands.Update;

public class UpdateIndividualCustomerCommand
    : IRequest<UpdatedIndividualCustomerResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NationalIdentity { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public decimal MonthlyIncome { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public string[] Roles =>
        [
            IndividualCustomersOperationClaims.Admin,
            IndividualCustomersOperationClaims.Write,
            IndividualCustomersOperationClaims.Update
        ];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetIndividualCustomers"];

    public class UpdateIndividualCustomerCommandHandler
        : IRequestHandler<UpdateIndividualCustomerCommand, UpdatedIndividualCustomerResponse>
    {
        private readonly IIndividualCustomerRepository _repository;
        private readonly IndividualCustomerBusinessRules _businessRules;
        private readonly ICreditScoringService _creditScoringService;

        public UpdateIndividualCustomerCommandHandler(
            IIndividualCustomerRepository repository,
            IndividualCustomerBusinessRules businessRules,
            ICreditScoringService creditScoringService
        )
        {
            _repository = repository;
            _businessRules = businessRules;
            _creditScoringService = creditScoringService;
        }

        public async Task<UpdatedIndividualCustomerResponse> Handle(
            UpdateIndividualCustomerCommand request,
            CancellationToken cancellationToken
        )
        {
            IndividualCustomer? entity = await _repository.GetAsync(
                predicate: c => c.Id == request.Id,
                cancellationToken: cancellationToken
            );
            string normalizedEmail = request.Email.Trim().ToLowerInvariant();
            await _businessRules.IndividualCustomerShouldExistWhenSelected(entity);
            await _businessRules.NationalIdentityShouldNotExistWhenUpdating(request.Id, request.NationalIdentity);
            await _businessRules.EmailShouldNotExistWhenUpdating(request.Id, normalizedEmail);
            await _businessRules.CustomerMustBeAtLeast18YearsOld(request.DateOfBirth);

            IndividualCustomerMapper.UpdateEntity(request, entity!);
            entity!.Email = normalizedEmail;
            entity.CreditScore = await _creditScoringService.CalculateIndividualCreditScoreAsync(
                entity.NationalIdentity,
                entity.MonthlyIncome,
                entity.DateOfBirth,
                cancellationToken
            );
            await _repository.UpdateAsync(entity);

            return IndividualCustomerMapper.ToUpdatedResponse(entity);
        }
    }
}

public class UpdateIndividualCustomerCommandValidator : AbstractValidator<UpdateIndividualCustomerCommand>
{
    public UpdateIndividualCustomerCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.FirstName).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(c => c.LastName).NotEmpty().MinimumLength(2).MaximumLength(100);
        RuleFor(c => c.NationalIdentity).NotEmpty().Length(11).Matches("^[1-9][0-9]{10}$");
        RuleFor(c => c.MonthlyIncome).GreaterThanOrEqualTo(0);
        RuleFor(c => c.PhoneNumber).NotEmpty().MaximumLength(20);
        RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(c => c.Address).NotEmpty().MaximumLength(500);
    }
}

public class UpdatedIndividualCustomerResponse : IResponse
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public bool IsActive { get; set; }
}
