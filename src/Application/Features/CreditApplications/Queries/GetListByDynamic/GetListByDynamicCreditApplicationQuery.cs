using Application.Features.CreditApplications.Constants;
using Application.Features.CreditApplications.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Dynamic;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CreditApplications.Queries.GetListByDynamic;

public class GetListByDynamicCreditApplicationQuery
    : IRequest<GetListResponse<GetListByDynamicCreditApplicationListItemDto>>,
        ISecuredRequest
{
    public PageRequest PageRequest { get; set; } = new();
    public DynamicQuery DynamicQuery { get; set; } = new();

    public string[] Roles => [CreditApplicationsOperationClaims.Admin, CreditApplicationsOperationClaims.Read];

    public class GetListByDynamicCreditApplicationQueryHandler
        : IRequestHandler<
            GetListByDynamicCreditApplicationQuery,
            GetListResponse<GetListByDynamicCreditApplicationListItemDto>
        >
    {
        private readonly ICreditApplicationRepository _repository;

        public GetListByDynamicCreditApplicationQueryHandler(ICreditApplicationRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListByDynamicCreditApplicationListItemDto>> Handle(
            GetListByDynamicCreditApplicationQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<CreditApplication> items = await _repository.GetListByDynamicAsync(
                dynamic: request.DynamicQuery,
                include: q => q.Include(ca => ca.Customer).Include(ca => ca.CreditType),
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return CreditApplicationMapper.ToGetListByDynamicResponse(items);
        }
    }
}

public class GetListByDynamicCreditApplicationListItemDto : IDto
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
    public CreditApplicationStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; }
}
