using Application.Features.CreditApplications.Constants;
using Application.Features.CreditApplications.Mappers;
using Application.Features.CreditApplications.Rules;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.CreditApplications.Queries.GetById;

public class GetByIdCreditApplicationQuery : IRequest<GetByIdCreditApplicationResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [CreditApplicationsOperationClaims.Admin, CreditApplicationsOperationClaims.Read];

    public class GetByIdCreditApplicationQueryHandler
        : IRequestHandler<GetByIdCreditApplicationQuery, GetByIdCreditApplicationResponse>
    {
        private readonly ICreditApplicationRepository _repository;
        private readonly CreditApplicationBusinessRules _businessRules;

        public GetByIdCreditApplicationQueryHandler(
            ICreditApplicationRepository repository,
            CreditApplicationBusinessRules businessRules
        )
        {
            _repository = repository;
            _businessRules = businessRules;
        }

        public async Task<GetByIdCreditApplicationResponse> Handle(
            GetByIdCreditApplicationQuery request,
            CancellationToken cancellationToken
        )
        {
            CreditApplication? entity = await _repository.GetAsync(
                predicate: ca => ca.Id == request.Id,
                include: q => q.Include(ca => ca.Customer).Include(ca => ca.CreditType).Include(ca => ca.Installments),
                enableTracking: false,
                cancellationToken: cancellationToken
            );
            await _businessRules.CreditApplicationShouldExistWhenSelected(entity);

            GetByIdCreditApplicationResponse response = CreditApplicationMapper.ToGetByIdResponse(entity!);
            response.Installments = response.Installments.OrderBy(i => i.InstallmentNumber).ToList();
            return response;
        }
    }
}

public class GetByIdCreditApplicationResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public Guid CreditTypeId { get; set; }
    public string CreditTypeName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }
    public decimal AppliedInterestRate { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public decimal TotalRepaymentAmount { get; set; }
    public CreditApplicationStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime ApplicationDate { get; set; }
    public DateTime? DecisionDate { get; set; }
    public IList<CreditInstallmentDto> Installments { get; set; } = [];
}

public class CreditInstallmentDto : IDto
{
    public Guid Id { get; set; }
    public int InstallmentNumber { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public InstallmentStatus Status { get; set; }
    public DateTime? PaidDate { get; set; }
}
