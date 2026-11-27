using Application.Services.CreditCalculationService;
using Domain.Entities;
using Domain.Enums;
using Xunit;

namespace BankingCreditSystem.Application.Tests.Services;

public class CreditCalculationManagerTests
{
    private readonly CreditCalculationManager _sut = new();

    [Theory]
    [InlineData(1750, 3.49, 3.14)]
    [InlineData(1550, 3.49, 3.29)]
    [InlineData(1350, 3.49, 3.49)]
    [InlineData(1150, 3.49, 3.74)]
    [InlineData(900, 3.49, 3.99)]
    public void Calculate_ShouldAdjustInterestRateByCreditScore(int creditScore, decimal baseRate, decimal expectedRate)
    {
        CreditCalculationResult result = _sut.Calculate(100_000m, 12, baseRate, creditScore);

        Assert.Equal(expectedRate, result.AppliedMonthlyInterestRate);
        Assert.True(result.MonthlyInstallment > 0);
        Assert.True(result.TotalRepaymentAmount > 100_000m);
        Assert.Equal(result.TotalRepaymentAmount - 100_000m, result.TotalInterestAmount);
    }

    [Fact]
    public void GenerateInstallmentSchedule_ShouldSumPrincipalsExactlyToRequestedAmount()
    {
        Guid applicationId = Guid.NewGuid();
        decimal principal = 100_000m;
        int termMonths = 12;
        DateOnly firstDueDate = new(2026, 12, 1);

        IReadOnlyList<CreditInstallment> schedule = _sut.GenerateInstallmentSchedule(
            applicationId,
            principal,
            termMonths,
            3.49m,
            firstDueDate
        );

        Assert.Equal(termMonths, schedule.Count);
        Assert.Equal(principal, schedule.Sum(i => i.PrincipalAmount));
        Assert.All(schedule, i =>
        {
            Assert.Equal(applicationId, i.CreditApplicationId);
            Assert.Equal(InstallmentStatus.Pending, i.Status);
            Assert.Equal(i.PrincipalAmount + i.InterestAmount, i.TotalAmount);
        });
        Assert.Equal(firstDueDate, schedule[0].DueDate);
        Assert.Equal(firstDueDate.AddMonths(11), schedule[^1].DueDate);
    }
}
