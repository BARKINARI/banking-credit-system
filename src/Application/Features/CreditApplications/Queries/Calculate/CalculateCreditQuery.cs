using Application.Features.CreditApplications.Mappers;
using Application.Features.CreditApplications.Queries.GetById;
using Application.Features.CreditApplications.Rules;
using Application.Services.CreditCalculationService;
using Application.Services.Repositories;
using Domain.Entities;
using FluentValidation;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CreditApplications.Queries.Calculate;

public class CalculateCreditQuery : IRequest<CalculateCreditResponse>
{
    public Guid CreditTypeId { get; set; }
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }
    public int CreditScore { get; set; } = 1300;

    public class CalculateCreditQueryHandler : IRequestHandler<CalculateCreditQuery, CalculateCreditResponse>
    {
        private readonly ICreditTypeRepository _creditTypeRepository;
        private readonly ICreditCalculationService _calculationService;
        private readonly CreditApplicationBusinessRules _businessRules;

        public CalculateCreditQueryHandler(
            ICreditTypeRepository creditTypeRepository,
            ICreditCalculationService calculationService,
            CreditApplicationBusinessRules businessRules
        )
        {
            _creditTypeRepository = creditTypeRepository;
            _calculationService = calculationService;
            _businessRules = businessRules;
        }

        public async Task<CalculateCreditResponse> Handle(CalculateCreditQuery request, CancellationToken cancellationToken)
        {
            CreditType? creditType = await _creditTypeRepository.GetAsync(
                predicate: ct => ct.Id == request.CreditTypeId,
                enableTracking: false,
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditTypeShouldExistAndBeActive(creditType);
            await _businessRules.RequestedAmountShouldBeWithinLimits(request.RequestedAmount, creditType!);
            await _businessRules.RequestedTermShouldBeWithinLimits(request.RequestedTermMonths, creditType!);

            CreditCalculationResult calc = _calculationService.Calculate(
                request.RequestedAmount,
                request.RequestedTermMonths,
                creditType!.BaseInterestRate,
                request.CreditScore
            );

            DateOnly firstDueDate = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(1);
            IReadOnlyList<CreditInstallment> schedule = _calculationService.GenerateInstallmentSchedule(
                Guid.Empty,
                request.RequestedAmount,
                request.RequestedTermMonths,
                calc.AppliedMonthlyInterestRate,
                firstDueDate
            );

            return new CalculateCreditResponse
            {
                CreditTypeId = creditType.Id,
                CreditTypeName = creditType.Name,
                RequestedAmount = request.RequestedAmount,
                RequestedTermMonths = request.RequestedTermMonths,
                AppliedInterestRate = calc.AppliedMonthlyInterestRate,
                MonthlyInstallment = calc.MonthlyInstallment,
                TotalRepaymentAmount = calc.TotalRepaymentAmount,
                TotalInterestAmount = calc.TotalInterestAmount,
                InstallmentPreview = schedule.Select(CreditApplicationMapper.ToInstallmentDto).ToList()
            };
        }
    }
}

public class CalculateCreditQueryValidator : AbstractValidator<CalculateCreditQuery>
{
    public CalculateCreditQueryValidator()
    {
        RuleFor(q => q.CreditTypeId).NotEmpty();
        RuleFor(q => q.RequestedAmount).GreaterThan(0);
        RuleFor(q => q.RequestedTermMonths).GreaterThan(0);
        RuleFor(q => q.CreditScore).InclusiveBetween(0, 1900);
    }
}

public class CalculateCreditResponse : IResponse
{
    public Guid CreditTypeId { get; set; }
    public string CreditTypeName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }
    public decimal AppliedInterestRate { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public decimal TotalRepaymentAmount { get; set; }
    public decimal TotalInterestAmount { get; set; }
    public IList<CreditInstallmentDto> InstallmentPreview { get; set; } = [];
}
