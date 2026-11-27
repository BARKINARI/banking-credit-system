namespace Application.Services.CreditScoringService;

public interface ICreditScoringService
{
    Task<int> CalculateIndividualCreditScoreAsync(
        string nationalIdentity,
        decimal monthlyIncome,
        DateOnly dateOfBirth,
        CancellationToken cancellationToken = default
    );

    Task<int> CalculateCorporateCreditScoreAsync(
        string taxNumber,
        decimal annualRevenue,
        DateOnly foundationDate,
        CancellationToken cancellationToken = default
    );
}
