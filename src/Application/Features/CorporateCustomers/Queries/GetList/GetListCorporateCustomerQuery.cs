using Application.Features.CorporateCustomers.Constants;
using Application.Features.CorporateCustomers.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CorporateCustomers.Queries.GetList;

public class GetListCorporateCustomerQuery
    : IRequest<GetListResponse<GetListCorporateCustomerListItemDto>>,
        ISecuredRequest,
        ICachableRequest
{
    public PageRequest PageRequest { get; set; } = new();

    public string[] Roles => [CorporateCustomersOperationClaims.Admin, CorporateCustomersOperationClaims.Read];

    public bool BypassCache { get; }
    public string CacheKey => $"GetListCorporateCustomers({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCorporateCustomers";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCorporateCustomerQueryHandler
        : IRequestHandler<GetListCorporateCustomerQuery, GetListResponse<GetListCorporateCustomerListItemDto>>
    {
        private readonly ICorporateCustomerRepository _repository;

        public GetListCorporateCustomerQueryHandler(ICorporateCustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListCorporateCustomerListItemDto>> Handle(
            GetListCorporateCustomerQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<CorporateCustomer> items = await _repository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return CorporateCustomerMapper.ToGetListResponse(items);
        }
    }
}

public class GetListCorporateCustomerListItemDto : IDto
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}
