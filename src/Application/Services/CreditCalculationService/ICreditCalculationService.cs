using Domain.Entities;

namespace Application.Services.CreditCalculationService;

public sealed record CreditCalculationResult(
    decimal AppliedMonthlyInterestRate,
    decimal MonthlyInstallment,
    decimal TotalRepaymentAmount,
    decimal TotalInterestAmount
);

public interface ICreditCalculationService
{
    CreditCalculationResult Calculate(decimal principalAmount, int termMonths, decimal baseMonthlyInterestRate, int customerCreditScore);

    IReadOnlyList<CreditInstallment> GenerateInstallmentSchedule(
        Guid creditApplicationId,
        decimal principalAmount,
        int termMonths,
        decimal appliedMonthlyInterestRate,
        DateOnly firstDueDate
    );
}
