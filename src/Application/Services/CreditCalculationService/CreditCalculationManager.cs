using Domain.Entities;
using Domain.Enums;

namespace Application.Services.CreditCalculationService;

public class CreditCalculationManager : ICreditCalculationService
{
    public CreditCalculationResult Calculate(
        decimal principalAmount,
        int termMonths,
        decimal baseMonthlyInterestRate,
        int customerCreditScore
    )
    {
        decimal appliedRate = AdjustRateByCreditScore(baseMonthlyInterestRate, customerCreditScore);
        decimal monthlyInstallment = CalculateMonthlyInstallment(principalAmount, termMonths, appliedRate);
        IReadOnlyList<CreditInstallment> schedule = GenerateInstallmentSchedule(
            Guid.Empty,
            principalAmount,
            termMonths,
            appliedRate,
            DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(1)
        );
        decimal totalRepayment = schedule.Sum(i => i.TotalAmount);
        decimal totalInterest = Math.Round(totalRepayment - principalAmount, 2, MidpointRounding.AwayFromZero);

        return new CreditCalculationResult(
            AppliedMonthlyInterestRate: appliedRate,
            MonthlyInstallment: monthlyInstallment,
            TotalRepaymentAmount: totalRepayment,
            TotalInterestAmount: totalInterest
        );
    }

    public IReadOnlyList<CreditInstallment> GenerateInstallmentSchedule(
        Guid creditApplicationId,
        decimal principalAmount,
        int termMonths,
        decimal appliedMonthlyInterestRate,
        DateOnly firstDueDate
    )
    {
        decimal monthlyInstallment = CalculateMonthlyInstallment(principalAmount, termMonths, appliedMonthlyInterestRate);
        decimal monthlyRate = appliedMonthlyInterestRate / 100m;
        decimal remainingPrincipal = principalAmount;
        List<CreditInstallment> installments = new(termMonths);

        for (int i = 1; i <= termMonths; i++)
        {
            decimal interestAmount = Math.Round(remainingPrincipal * monthlyRate, 2, MidpointRounding.AwayFromZero);
            decimal principalPortion;
            decimal totalAmount;

            if (i == termMonths)
            {
                principalPortion = Math.Round(remainingPrincipal, 2, MidpointRounding.AwayFromZero);
                totalAmount = principalPortion + interestAmount;
            }
            else
            {
                principalPortion = Math.Round(monthlyInstallment - interestAmount, 2, MidpointRounding.AwayFromZero);
                totalAmount = monthlyInstallment;
            }

            remainingPrincipal -= principalPortion;

            installments.Add(
                new CreditInstallment
                {
                    CreditApplicationId = creditApplicationId,
                    InstallmentNumber = i,
                    DueDate = firstDueDate.AddMonths(i - 1),
                    PrincipalAmount = principalPortion,
                    InterestAmount = interestAmount,
                    TotalAmount = totalAmount,
                    Status = InstallmentStatus.Pending
                }
            );
        }

        return installments;
    }

    private static decimal AdjustRateByCreditScore(decimal baseRate, int creditScore)
    {
        decimal adjustment = creditScore switch
        {
            >= 1700 => -0.35m,
            >= 1500 => -0.20m,
            >= 1300 => 0.00m,
            >= 1100 => 0.25m,
            _ => 0.50m
        };

        return Math.Max(0.10m, Math.Round(baseRate + adjustment, 4, MidpointRounding.AwayFromZero));
    }

    private static decimal CalculateMonthlyInstallment(decimal principalAmount, int termMonths, decimal monthlyInterestRatePercent)
    {
        if (monthlyInterestRatePercent <= 0)
            return Math.Round(principalAmount / termMonths, 2, MidpointRounding.AwayFromZero);

        double r = (double)(monthlyInterestRatePercent / 100m);
        double factor = Math.Pow(1 + r, termMonths);
        double payment = (double)principalAmount * (r * factor) / (factor - 1);

        return Math.Round((decimal)payment, 2, MidpointRounding.AwayFromZero);
    }
}
