using Application.Features.CorporateCustomers.Constants;
using Application.Features.CorporateCustomers.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Dynamic;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CorporateCustomers.Queries.GetListByDynamic;

public class GetListByDynamicCorporateCustomerQuery
    : IRequest<GetListResponse<GetListByDynamicCorporateCustomerListItemDto>>,
        ISecuredRequest
{
    public PageRequest PageRequest { get; set; } = new();
    public DynamicQuery DynamicQuery { get; set; } = new();

    public string[] Roles => [CorporateCustomersOperationClaims.Admin, CorporateCustomersOperationClaims.Read];

    public class GetListByDynamicCorporateCustomerQueryHandler
        : IRequestHandler<
            GetListByDynamicCorporateCustomerQuery,
            GetListResponse<GetListByDynamicCorporateCustomerListItemDto>
        >
    {
        private readonly ICorporateCustomerRepository _repository;

        public GetListByDynamicCorporateCustomerQueryHandler(ICorporateCustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListByDynamicCorporateCustomerListItemDto>> Handle(
            GetListByDynamicCorporateCustomerQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<CorporateCustomer> items = await _repository.GetListByDynamicAsync(
                dynamic: request.DynamicQuery,
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return CorporateCustomerMapper.ToGetListByDynamicResponse(items);
        }
    }
}

public class GetListByDynamicCorporateCustomerListItemDto : IDto
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal AnnualRevenue { get; set; }
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}
