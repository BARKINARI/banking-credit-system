using Application.Services.CreditScoringService;

namespace Infrastructure.Adapters.CreditScoring;

/// <summary>
/// Default rule-based credit scoring adapter (0-1900 scale).
/// Can be swapped with an external KKB/Findeks API adapter via DI without changing Application or Domain.
/// </summary>
public class RuleBasedCreditScoringAdapter : ICreditScoringService
{
    public Task<int> CalculateIndividualCreditScoreAsync(
        string nationalIdentity,
        decimal monthlyIncome,
        DateOnly dateOfBirth,
        CancellationToken cancellationToken = default
    )
    {
        int score = 1150;

        score += monthlyIncome switch
        {
            >= 150_000m => 350,
            >= 75_000m => 250,
            >= 35_000m => 150,
            >= 17_000m => 75,
            _ => -100
        };

        int age = DateOnly.FromDateTime(DateTime.UtcNow).Year - dateOfBirth.Year;
        score += age switch
        {
            >= 30 and <= 55 => 120,
            >= 25 and < 30 => 60,
            > 55 and <= 65 => 40,
            _ => 0
        };

        return Task.FromResult(Math.Clamp(score, 0, 1900));
    }

    public Task<int> CalculateCorporateCreditScoreAsync(
        string taxNumber,
        decimal annualRevenue,
        DateOnly foundationDate,
        CancellationToken cancellationToken = default
    )
    {
        int score = 1200;

        score += annualRevenue switch
        {
            >= 50_000_000m => 400,
            >= 10_000_000m => 300,
            >= 2_000_000m => 180,
            >= 500_000m => 80,
            _ => -100
        };

        int companyAge = DateOnly.FromDateTime(DateTime.UtcNow).Year - foundationDate.Year;
        score += companyAge switch
        {
            >= 10 => 180,
            >= 5 => 120,
            >= 2 => 50,
            _ => -50
        };

        return Task.FromResult(Math.Clamp(score, 0, 1900));
    }
}
