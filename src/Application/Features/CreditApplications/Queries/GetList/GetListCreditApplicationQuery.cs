using Application.Features.CreditApplications.Constants;
using Application.Features.CreditApplications.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CreditApplications.Queries.GetList;

public class GetListCreditApplicationQuery
    : IRequest<GetListResponse<GetListCreditApplicationListItemDto>>,
        ISecuredRequest,
        ICachableRequest
{
    public PageRequest PageRequest { get; set; } = new();

    public string[] Roles => [CreditApplicationsOperationClaims.Admin, CreditApplicationsOperationClaims.Read];

    public bool BypassCache { get; }
    public string CacheKey => $"GetListCreditApplications({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCreditApplications";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCreditApplicationQueryHandler
        : IRequestHandler<GetListCreditApplicationQuery, GetListResponse<GetListCreditApplicationListItemDto>>
    {
        private readonly ICreditApplicationRepository _repository;

        public GetListCreditApplicationQueryHandler(ICreditApplicationRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListCreditApplicationListItemDto>> Handle(
            GetListCreditApplicationQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<CreditApplication> items = await _repository.GetListAsync(
                include: q => q.Include(ca => ca.Customer).Include(ca => ca.CreditType),
                orderBy: q => q.OrderByDescending(ca => ca.ApplicationDate),
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return CreditApplicationMapper.ToGetListResponse(items);
        }
    }
}

public class GetListCreditApplicationListItemDto : IDto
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
