using System.Linq.Expressions;
using Application.Features.CreditApplications.Commands.Approve;
using Application.Features.CreditApplications.Commands.Cancel;
using Application.Features.CreditApplications.Commands.Create;
using Application.Features.CreditApplications.Commands.Reject;
using Application.Features.CreditApplications.Rules;
using Application.Services.CreditCalculationService;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Xunit;

namespace BankingCreditSystem.Application.Tests.Features.CreditApplications;

public class CreditApplicationWorkflowTests
{
    private readonly Mock<ICreditApplicationRepository> _applicationRepoMock = new();
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();
    private readonly Mock<ICreditTypeRepository> _creditTypeRepoMock = new();
    private readonly Mock<ICreditInstallmentRepository> _installmentRepoMock = new();
    private readonly Mock<ILocalizationService> _localizationMock = new();
    private readonly CreditCalculationManager _calculationService = new();
    private readonly CreditApplicationBusinessRules _rules;

    public CreditApplicationWorkflowTests()
    {
        _localizationMock
            .Setup(l => l.GetLocalizedAsync(It.IsAny<string>(), It.IsAny<string?>()))
            .ReturnsAsync((string key, string? _) => key);

        _rules = new CreditApplicationBusinessRules(_applicationRepoMock.Object, _localizationMock.Object);
    }

    private static IndividualCustomer CreateEligibleIndividualCustomer(int creditScore = 1500, decimal monthlyIncome = 100_000m) =>
        new()
        {
            Id = Guid.NewGuid(),
            CustomerNumber = "IND-20261123-ABC123",
            FirstName = "Ayse",
            LastName = "Demir",
            NationalIdentity = "22345678901",
            DateOfBirth = new DateOnly(1990, 3, 15),
            MonthlyIncome = monthlyIncome,
            CreditScore = creditScore,
            IsActive = true,
            Email = "ayse@example.com",
            PhoneNumber = "+905559998877",
            Address = "Izmir"
        };

    private static CreditType CreateIndividualCreditType() =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Bireysel Ihtiyac Kredisi",
            Description = "Test",
            CustomerType = CustomerType.Individual,
            MinAmount = 5_000m,
            MaxAmount = 250_000m,
            MinTermMonths = 3,
            MaxTermMonths = 36,
            BaseInterestRate = 3.49m,
            MinCreditScore = 1100,
            IsActive = true
        };

    [Fact]
    public async Task CreateApplication_WhenEligible_ShouldCreatePendingApplication()
    {
        IndividualCustomer customer = CreateEligibleIndividualCustomer();
        CreditType creditType = CreateIndividualCreditType();

        SetupCustomerAndCreditType(customer, creditType);
        _applicationRepoMock
            .Setup(r =>
                r.AnyAsync(
                    It.IsAny<Expression<Func<CreditApplication, bool>>>(),
                    It.IsAny<Func<IQueryable<CreditApplication>, IIncludableQueryable<CreditApplication, object>>?>(),
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(false);
        _applicationRepoMock
            .Setup(r => r.AddAsync(It.IsAny<CreditApplication>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CreditApplication a, CancellationToken _) => a);

        var handler = new CreateCreditApplicationCommand.CreateCreditApplicationCommandHandler(
            _applicationRepoMock.Object,
            _customerRepoMock.Object,
            _creditTypeRepoMock.Object,
            _calculationService,
            _rules
        );

        CreatedCreditApplicationResponse response = await handler.Handle(
            new CreateCreditApplicationCommand
            {
                CustomerId = customer.Id,
                CreditTypeId = creditType.Id,
                RequestedAmount = 100_000m,
                RequestedTermMonths = 12
            },
            CancellationToken.None
        );

        Assert.Equal(CreditApplicationStatus.Pending, response.Status);
        Assert.Equal(3.29m, response.AppliedInterestRate);
        Assert.True(response.MonthlyInstallment > 0);
        Assert.True(response.TotalRepaymentAmount > 100_000m);
    }

    [Fact]
    public async Task CreateApplication_WhenCreditScoreInsufficient_ShouldThrowBusinessException()
    {
        IndividualCustomer customer = CreateEligibleIndividualCustomer(creditScore: 950);
        CreditType creditType = CreateIndividualCreditType();
        SetupCustomerAndCreditType(customer, creditType);

        var handler = new CreateCreditApplicationCommand.CreateCreditApplicationCommandHandler(
            _applicationRepoMock.Object,
            _customerRepoMock.Object,
            _creditTypeRepoMock.Object,
            _calculationService,
            _rules
        );

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(
                new CreateCreditApplicationCommand
                {
                    CustomerId = customer.Id,
                    CreditTypeId = creditType.Id,
                    RequestedAmount = 50_000m,
                    RequestedTermMonths = 12
                },
                CancellationToken.None
            )
        );
    }

    [Fact]
    public async Task CreateApplication_WhenCustomerTypeMismatches_ShouldThrowBusinessException()
    {
        IndividualCustomer customer = CreateEligibleIndividualCustomer();
        CreditType corporateCredit = CreateIndividualCreditType();
        corporateCredit.CustomerType = CustomerType.Corporate;
        SetupCustomerAndCreditType(customer, corporateCredit);

        var handler = new CreateCreditApplicationCommand.CreateCreditApplicationCommandHandler(
            _applicationRepoMock.Object,
            _customerRepoMock.Object,
            _creditTypeRepoMock.Object,
            _calculationService,
            _rules
        );

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(
                new CreateCreditApplicationCommand
                {
                    CustomerId = customer.Id,
                    CreditTypeId = corporateCredit.Id,
                    RequestedAmount = 100_000m,
                    RequestedTermMonths = 12
                },
                CancellationToken.None
            )
        );
    }

    [Fact]
    public async Task CreateApplication_WhenInstallmentExceedsHalfOfMonthlyIncome_ShouldThrowBusinessException()
    {
        IndividualCustomer customer = CreateEligibleIndividualCustomer(creditScore: 1500, monthlyIncome: 15_000m);
        CreditType creditType = CreateIndividualCreditType();
        SetupCustomerAndCreditType(customer, creditType);
        _applicationRepoMock
            .Setup(r =>
                r.AnyAsync(
                    It.IsAny<Expression<Func<CreditApplication, bool>>>(),
                    It.IsAny<Func<IQueryable<CreditApplication>, IIncludableQueryable<CreditApplication, object>>?>(),
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(false);

        var handler = new CreateCreditApplicationCommand.CreateCreditApplicationCommandHandler(
            _applicationRepoMock.Object,
            _customerRepoMock.Object,
            _creditTypeRepoMock.Object,
            _calculationService,
            _rules
        );

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(
                new CreateCreditApplicationCommand
                {
                    CustomerId = customer.Id,
                    CreditTypeId = creditType.Id,
                    RequestedAmount = 200_000m,
                    RequestedTermMonths = 12
                },
                CancellationToken.None
            )
        );
    }

    [Fact]
    public async Task ApproveApplication_WhenPending_ShouldApproveAndGenerateInstallmentSchedule()
    {
        CreditApplication app = new()
        {
            Id = Guid.NewGuid(),
            RequestedAmount = 60_000m,
            RequestedTermMonths = 6,
            AppliedInterestRate = 3.29m,
            MonthlyInstallment = 11_169.36m,
            TotalRepaymentAmount = 67_016.16m,
            Status = CreditApplicationStatus.Pending,
            Customer = CreateEligibleIndividualCustomer(),
            CreditType = CreateIndividualCreditType()
        };

        _applicationRepoMock
            .Setup(r =>
                r.GetAsync(
                    It.IsAny<Expression<Func<CreditApplication, bool>>>(),
                    It.IsAny<Func<IQueryable<CreditApplication>, IIncludableQueryable<CreditApplication, object>>?>(),
                    false,
                    true,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(app);
        _applicationRepoMock
            .Setup(r => r.UpdateAsync(It.IsAny<CreditApplication>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CreditApplication a, CancellationToken _) => a);
        _installmentRepoMock
            .Setup(r => r.AddRangeAsync(It.IsAny<ICollection<CreditInstallment>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ICollection<CreditInstallment> list, CancellationToken _) => list);

        var handler = new ApproveCreditApplicationCommand.ApproveCreditApplicationCommandHandler(
            _applicationRepoMock.Object,
            _installmentRepoMock.Object,
            _calculationService,
            _rules
        );

        ApprovedCreditApplicationResponse response = await handler.Handle(
            new ApproveCreditApplicationCommand { Id = app.Id },
            CancellationToken.None
        );

        Assert.Equal(CreditApplicationStatus.Approved, response.Status);
        Assert.NotNull(response.DecisionDate);
        Assert.Equal(6, response.Installments.Count);
        Assert.Equal(60_000m, response.Installments.Sum(i => i.PrincipalAmount));
        Assert.Equal(response.TotalRepaymentAmount, response.Installments.Sum(i => i.TotalAmount));
        _installmentRepoMock.Verify(
            r => r.AddRangeAsync(It.Is<ICollection<CreditInstallment>>(l => l.Count == 6), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task ApproveApplication_WhenCustomerBecameInactive_ShouldThrowBusinessException()
    {
        IndividualCustomer inactiveCustomer = CreateEligibleIndividualCustomer();
        inactiveCustomer.IsActive = false;

        CreditApplication app = new()
        {
            Id = Guid.NewGuid(),
            RequestedAmount = 60_000m,
            RequestedTermMonths = 6,
            AppliedInterestRate = 3.29m,
            Status = CreditApplicationStatus.Pending,
            Customer = inactiveCustomer,
            CreditType = CreateIndividualCreditType()
        };

        _applicationRepoMock
            .Setup(r =>
                r.GetAsync(
                    It.IsAny<Expression<Func<CreditApplication, bool>>>(),
                    It.IsAny<Func<IQueryable<CreditApplication>, IIncludableQueryable<CreditApplication, object>>?>(),
                    false,
                    true,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(app);

        var handler = new ApproveCreditApplicationCommand.ApproveCreditApplicationCommandHandler(
            _applicationRepoMock.Object,
            _installmentRepoMock.Object,
            _calculationService,
            _rules
        );

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new ApproveCreditApplicationCommand { Id = app.Id }, CancellationToken.None)
        );
    }

    [Fact]
    public async Task RejectAndCancelApplication_ShouldEnforceStatusTransitions()
    {
        CreditApplication pendingApp = new() { Id = Guid.NewGuid(), Status = CreditApplicationStatus.Pending };

        _applicationRepoMock
            .Setup(r =>
                r.GetAsync(
                    It.IsAny<Expression<Func<CreditApplication, bool>>>(),
                    It.IsAny<Func<IQueryable<CreditApplication>, IIncludableQueryable<CreditApplication, object>>?>(),
                    false,
                    true,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(pendingApp);
        _applicationRepoMock
            .Setup(r => r.UpdateAsync(It.IsAny<CreditApplication>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CreditApplication a, CancellationToken _) => a);

        var rejectHandler = new RejectCreditApplicationCommand.RejectCreditApplicationCommandHandler(
            _applicationRepoMock.Object,
            _rules
        );

        RejectedCreditApplicationResponse rejected = await rejectHandler.Handle(
            new RejectCreditApplicationCommand { Id = pendingApp.Id, RejectionReason = "Insufficient collateral" },
            CancellationToken.None
        );

        Assert.Equal(CreditApplicationStatus.Rejected, rejected.Status);
        Assert.Equal("Insufficient collateral", rejected.RejectionReason);

        var cancelHandler = new CancelCreditApplicationCommand.CancelCreditApplicationCommandHandler(
            _applicationRepoMock.Object,
            _rules
        );

        await Assert.ThrowsAsync<BusinessException>(() =>
            cancelHandler.Handle(new CancelCreditApplicationCommand { Id = pendingApp.Id }, CancellationToken.None)
        );
    }

    private void SetupCustomerAndCreditType(Customer customer, CreditType creditType)
    {
        _customerRepoMock
            .Setup(r =>
                r.GetAsync(
                    It.IsAny<Expression<Func<Customer, bool>>>(),
                    It.IsAny<Func<IQueryable<Customer>, IIncludableQueryable<Customer, object>>?>(),
                    false,
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(customer);

        _creditTypeRepoMock
            .Setup(r =>
                r.GetAsync(
                    It.IsAny<Expression<Func<CreditType, bool>>>(),
                    It.IsAny<Func<IQueryable<CreditType>, IIncludableQueryable<CreditType, object>>?>(),
                    false,
                    false,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(creditType);
    }
}
