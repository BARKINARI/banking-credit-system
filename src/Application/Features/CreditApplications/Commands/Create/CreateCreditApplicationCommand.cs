using Application.Features.CreditApplications.Constants;
using Application.Features.CreditApplications.Mappers;
using Application.Features.CreditApplications.Rules;
using Application.Services.CreditCalculationService;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CreditApplications.Commands.Create;

public class CreateCreditApplicationCommand
    : IRequest<CreatedCreditApplicationResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest
{
    public Guid CustomerId { get; set; }
    public Guid CreditTypeId { get; set; }
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }

    public string[] Roles =>
        [
            CreditApplicationsOperationClaims.Admin,
            CreditApplicationsOperationClaims.Write,
            CreditApplicationsOperationClaims.Create
        ];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCreditApplications"];

    public class CreateCreditApplicationCommandHandler
        : IRequestHandler<CreateCreditApplicationCommand, CreatedCreditApplicationResponse>
    {
        private readonly ICreditApplicationRepository _applicationRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ICreditTypeRepository _creditTypeRepository;
        private readonly ICreditCalculationService _calculationService;
        private readonly CreditApplicationBusinessRules _businessRules;

        public CreateCreditApplicationCommandHandler(
            ICreditApplicationRepository applicationRepository,
            ICustomerRepository customerRepository,
            ICreditTypeRepository creditTypeRepository,
            ICreditCalculationService calculationService,
            CreditApplicationBusinessRules businessRules
        )
        {
            _applicationRepository = applicationRepository;
            _customerRepository = customerRepository;
            _creditTypeRepository = creditTypeRepository;
            _calculationService = calculationService;
            _businessRules = businessRules;
        }

        public async Task<CreatedCreditApplicationResponse> Handle(
            CreateCreditApplicationCommand request,
            CancellationToken cancellationToken
        )
        {
            Customer? customer = await _customerRepository.GetAsync(
                predicate: c => c.Id == request.CustomerId,
                enableTracking: false,
                cancellationToken: cancellationToken
            );
            await _businessRules.CustomerShouldExistAndBeActive(customer);

            CreditType? creditType = await _creditTypeRepository.GetAsync(
                predicate: ct => ct.Id == request.CreditTypeId,
                enableTracking: false,
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditTypeShouldExistAndBeActive(creditType);

            await _businessRules.CustomerTypeShouldMatchCreditType(customer!, creditType!);
            await _businessRules.RequestedAmountShouldBeWithinLimits(request.RequestedAmount, creditType!);
            await _businessRules.RequestedTermShouldBeWithinLimits(request.RequestedTermMonths, creditType!);
            await _businessRules.CustomerCreditScoreShouldMeetMinimum(customer!, creditType!);
            await _businessRules.CustomerShouldNotHavePendingApplicationForSameCreditType(
                request.CustomerId,
                request.CreditTypeId
            );

            CreditCalculationResult calculation = _calculationService.Calculate(
                request.RequestedAmount,
                request.RequestedTermMonths,
                creditType!.BaseInterestRate,
                customer!.CreditScore
            );

            await _businessRules.InstallmentShouldNotExceedIndividualIncomeRatio(customer, calculation.MonthlyInstallment);

            CreditApplication application = new()
            {
                CustomerId = request.CustomerId,
                CreditTypeId = request.CreditTypeId,
                RequestedAmount = request.RequestedAmount,
                RequestedTermMonths = request.RequestedTermMonths,
                AppliedInterestRate = calculation.AppliedMonthlyInterestRate,
                MonthlyInstallment = calculation.MonthlyInstallment,
                TotalRepaymentAmount = calculation.TotalRepaymentAmount,
                Status = CreditApplicationStatus.Pending,
                ApplicationDate = DateTime.UtcNow
            };

            await _applicationRepository.AddAsync(application);

            return CreditApplicationMapper.ToCreatedResponse(application);
        }
    }
}

public class CreateCreditApplicationCommandValidator : AbstractValidator<CreateCreditApplicationCommand>
{
    public CreateCreditApplicationCommandValidator()
    {
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.CreditTypeId).NotEmpty();
        RuleFor(c => c.RequestedAmount).GreaterThan(0);
        RuleFor(c => c.RequestedTermMonths).GreaterThan(0);
    }
}

public class CreatedCreditApplicationResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public Guid CreditTypeId { get; set; }
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }
    public decimal AppliedInterestRate { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public decimal TotalRepaymentAmount { get; set; }
    public CreditApplicationStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; }
}
