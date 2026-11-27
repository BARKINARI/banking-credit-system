using System.Linq.Expressions;
using Application.Features.IndividualCustomers.Commands.Create;
using Application.Features.IndividualCustomers.Commands.Delete;
using Application.Features.IndividualCustomers.Rules;
using Application.Services.CreditScoringService;
using Application.Services.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Xunit;

namespace BankingCreditSystem.Application.Tests.Features.IndividualCustomers;

public class CreateIndividualCustomerCommandTests
{
    private readonly Mock<IIndividualCustomerRepository> _individualRepoMock = new();
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();
    private readonly Mock<ICreditApplicationRepository> _creditApplicationRepoMock = new();
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<ICreditScoringService> _scoringServiceMock = new();
    private readonly Mock<ILocalizationService> _localizationMock = new();
    private readonly IndividualCustomerBusinessRules _rules;
    private readonly CreateIndividualCustomerCommand.CreateIndividualCustomerCommandHandler _handler;

    public CreateIndividualCustomerCommandTests()
    {
        _localizationMock
            .Setup(l => l.GetLocalizedAsync(It.IsAny<string>(), It.IsAny<string?>()))
            .ReturnsAsync((string key, string? _) => key);

        _rules = new IndividualCustomerBusinessRules(
            _individualRepoMock.Object,
            _customerRepoMock.Object,
            _creditApplicationRepoMock.Object,
            _userRepoMock.Object,
            _localizationMock.Object
        );

        _handler = new CreateIndividualCustomerCommand.CreateIndividualCustomerCommandHandler(
            _individualRepoMock.Object,
            _rules,
            _scoringServiceMock.Object
        );
    }

    [Fact]
    public async Task Handle_WhenValid_ShouldCreateIndividualCustomerWithNormalizedEmailNumberAndScore()
    {
        _individualRepoMock
            .Setup(r =>
                r.AnyAsync(
                    It.IsAny<Expression<Func<IndividualCustomer, bool>>>(),
                    It.IsAny<Func<IQueryable<IndividualCustomer>, IIncludableQueryable<IndividualCustomer, object>>?>(),
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(false);
        _customerRepoMock
            .Setup(r =>
                r.AnyAsync(
                    It.IsAny<Expression<Func<Customer, bool>>>(),
                    It.IsAny<Func<IQueryable<Customer>, IIncludableQueryable<Customer, object>>?>(),
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(false);
        _scoringServiceMock
            .Setup(s => s.CalculateIndividualCreditScoreAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1480);
        _individualRepoMock
            .Setup(r => r.AddAsync(It.IsAny<IndividualCustomer>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IndividualCustomer c, CancellationToken _) => c);

        CreateIndividualCustomerCommand command = new()
        {
            FirstName = "Ahmet",
            LastName = "Yilmaz",
            NationalIdentity = "12345678901",
            DateOfBirth = new DateOnly(1992, 5, 10),
            MonthlyIncome = 85_000m,
            PhoneNumber = "+905551112233",
            Email = "  Ahmet.Yilmaz@Example.COM ",
            Address = "Istanbul"
        };

        CreatedIndividualCustomerResponse response = await _handler.Handle(command, CancellationToken.None);

        Assert.StartsWith("IND-", response.CustomerNumber);
        Assert.Equal("ahmet.yilmaz@example.com", response.Email);
        Assert.Equal(1480, response.CreditScore);
        Assert.True(response.IsActive);
        _individualRepoMock.Verify(r => r.AddAsync(It.IsAny<IndividualCustomer>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNationalIdentityAlreadyExists_ShouldThrowBusinessException()
    {
        _individualRepoMock
            .Setup(r =>
                r.AnyAsync(
                    It.IsAny<Expression<Func<IndividualCustomer, bool>>>(),
                    It.IsAny<Func<IQueryable<IndividualCustomer>, IIncludableQueryable<IndividualCustomer, object>>?>(),
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(true);

        CreateIndividualCustomerCommand command = new()
        {
            FirstName = "Ahmet",
            LastName = "Yilmaz",
            NationalIdentity = "12345678901",
            DateOfBirth = new DateOnly(1992, 5, 10),
            MonthlyIncome = 85_000m,
            PhoneNumber = "+905551112233",
            Email = "ahmet@example.com",
            Address = "Istanbul"
        };

        await Assert.ThrowsAsync<BusinessException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenCustomerUnder18_ShouldThrowBusinessException()
    {
        _individualRepoMock
            .Setup(r =>
                r.AnyAsync(
                    It.IsAny<Expression<Func<IndividualCustomer, bool>>>(),
                    It.IsAny<Func<IQueryable<IndividualCustomer>, IIncludableQueryable<IndividualCustomer, object>>?>(),
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(false);
        _customerRepoMock
            .Setup(r =>
                r.AnyAsync(
                    It.IsAny<Expression<Func<Customer, bool>>>(),
                    It.IsAny<Func<IQueryable<Customer>, IIncludableQueryable<Customer, object>>?>(),
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(false);

        CreateIndividualCustomerCommand command = new()
        {
            FirstName = "Genc",
            LastName = "Musteri",
            NationalIdentity = "12345678902",
            DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16),
            MonthlyIncome = 10_000m,
            PhoneNumber = "+905551112244",
            Email = "genc@example.com",
            Address = "Ankara"
        };

        await Assert.ThrowsAsync<BusinessException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_WhenCustomerHasActiveCreditApplications_ShouldThrowBusinessException()
    {
        Guid customerId = Guid.NewGuid();
        _individualRepoMock
            .Setup(r =>
                r.GetAsync(
                    It.IsAny<Expression<Func<IndividualCustomer, bool>>>(),
                    It.IsAny<Func<IQueryable<IndividualCustomer>, IIncludableQueryable<IndividualCustomer, object>>?>(),
                    false,
                    true,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new IndividualCustomer { Id = customerId });
        _creditApplicationRepoMock
            .Setup(r =>
                r.AnyAsync(
                    It.IsAny<Expression<Func<CreditApplication, bool>>>(),
                    It.IsAny<Func<IQueryable<CreditApplication>, IIncludableQueryable<CreditApplication, object>>?>(),
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(true);

        var deleteHandler = new DeleteIndividualCustomerCommand.DeleteIndividualCustomerCommandHandler(
            _individualRepoMock.Object,
            _rules
        );

        await Assert.ThrowsAsync<BusinessException>(() =>
            deleteHandler.Handle(new DeleteIndividualCustomerCommand { Id = customerId }, CancellationToken.None)
        );
    }
}
