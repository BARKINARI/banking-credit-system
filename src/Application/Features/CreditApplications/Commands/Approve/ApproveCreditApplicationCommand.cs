using Application.Features.CreditApplications.Constants;
using Application.Features.CreditApplications.Mappers;
using Application.Features.CreditApplications.Queries.GetById;
using Application.Features.CreditApplications.Rules;
using Application.Services.CreditCalculationService;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CreditApplications.Commands.Approve;

public class ApproveCreditApplicationCommand
    : IRequest<ApprovedCreditApplicationResponse>,
        ISecuredRequest,
        ILoggableRequest,
        ICacheRemoverRequest,
        ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [CreditApplicationsOperationClaims.Admin, CreditApplicationsOperationClaims.Approve];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCreditApplications"];

    public class ApproveCreditApplicationCommandHandler
        : IRequestHandler<ApproveCreditApplicationCommand, ApprovedCreditApplicationResponse>
    {
        private readonly ICreditApplicationRepository _applicationRepository;
        private readonly ICreditInstallmentRepository _installmentRepository;
        private readonly ICreditCalculationService _calculationService;
        private readonly CreditApplicationBusinessRules _businessRules;

        public ApproveCreditApplicationCommandHandler(
            ICreditApplicationRepository applicationRepository,
            ICreditInstallmentRepository installmentRepository,
            ICreditCalculationService calculationService,
            CreditApplicationBusinessRules businessRules
        )
        {
            _applicationRepository = applicationRepository;
            _installmentRepository = installmentRepository;
            _calculationService = calculationService;
            _businessRules = businessRules;
        }

        public async Task<ApprovedCreditApplicationResponse> Handle(
            ApproveCreditApplicationCommand request,
            CancellationToken cancellationToken
        )
        {
            CreditApplication? application = await _applicationRepository.GetAsync(
                predicate: ca => ca.Id == request.Id,
                include: q => q.Include(ca => ca.Customer).Include(ca => ca.CreditType),
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditApplicationShouldExistWhenSelected(application);
            await _businessRules.ApplicationShouldBeApprovable(application!);
            await _businessRules.CustomerShouldExistAndBeActive(application!.Customer);
            await _businessRules.CreditTypeShouldExistAndBeActive(application.CreditType);

            DateTime now = DateTime.UtcNow;
            DateOnly firstDueDate = DateOnly.FromDateTime(now).AddMonths(1);
            IReadOnlyList<CreditInstallment> installments = _calculationService.GenerateInstallmentSchedule(
                application.Id,
                application.RequestedAmount,
                application.RequestedTermMonths,
                application.AppliedInterestRate,
                firstDueDate
            );

            application.Status = CreditApplicationStatus.Approved;
            application.DecisionDate = now;
            application.RejectionReason = null;
            application.TotalRepaymentAmount = installments.Sum(i => i.TotalAmount);

            await _applicationRepository.UpdateAsync(application);
            await _installmentRepository.AddRangeAsync(installments.ToList());
            application.Installments = installments.ToList();

            return CreditApplicationMapper.ToApprovedResponse(application);
        }
    }
}

public class ApproveCreditApplicationCommandValidator : AbstractValidator<ApproveCreditApplicationCommand>
{
    public ApproveCreditApplicationCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}

public class ApprovedCreditApplicationResponse : IResponse
{
    public Guid Id { get; set; }
    public CreditApplicationStatus Status { get; set; }
    public DateTime? DecisionDate { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public decimal TotalRepaymentAmount { get; set; }
    public IList<CreditInstallmentDto> Installments { get; set; } = [];
}
