using Application.Features.IndividualCustomers.Constants;
using Application.Features.IndividualCustomers.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.IndividualCustomers.Queries.GetList;

public class GetListIndividualCustomerQuery
    : IRequest<GetListResponse<GetListIndividualCustomerListItemDto>>,
        ISecuredRequest,
        ICachableRequest
{
    public PageRequest PageRequest { get; set; } = new();

    public string[] Roles => [IndividualCustomersOperationClaims.Admin, IndividualCustomersOperationClaims.Read];

    public bool BypassCache { get; }
    public string CacheKey => $"GetListIndividualCustomers({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetIndividualCustomers";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListIndividualCustomerQueryHandler
        : IRequestHandler<GetListIndividualCustomerQuery, GetListResponse<GetListIndividualCustomerListItemDto>>
    {
        private readonly IIndividualCustomerRepository _repository;

        public GetListIndividualCustomerQueryHandler(IIndividualCustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListIndividualCustomerListItemDto>> Handle(
            GetListIndividualCustomerQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<IndividualCustomer> items = await _repository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return IndividualCustomerMapper.ToGetListResponse(items);
        }
    }
}

public class GetListIndividualCustomerListItemDto : IDto
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}
