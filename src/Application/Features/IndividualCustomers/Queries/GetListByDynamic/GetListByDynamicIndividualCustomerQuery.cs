using Application.Features.IndividualCustomers.Constants;
using Application.Features.IndividualCustomers.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Dynamic;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.IndividualCustomers.Queries.GetListByDynamic;

public class GetListByDynamicIndividualCustomerQuery
    : IRequest<GetListResponse<GetListByDynamicIndividualCustomerListItemDto>>,
        ISecuredRequest
{
    public PageRequest PageRequest { get; set; } = new();
    public DynamicQuery DynamicQuery { get; set; } = new();

    public string[] Roles => [IndividualCustomersOperationClaims.Admin, IndividualCustomersOperationClaims.Read];

    public class GetListByDynamicIndividualCustomerQueryHandler
        : IRequestHandler<
            GetListByDynamicIndividualCustomerQuery,
            GetListResponse<GetListByDynamicIndividualCustomerListItemDto>
        >
    {
        private readonly IIndividualCustomerRepository _repository;

        public GetListByDynamicIndividualCustomerQueryHandler(IIndividualCustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListByDynamicIndividualCustomerListItemDto>> Handle(
            GetListByDynamicIndividualCustomerQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<IndividualCustomer> items = await _repository.GetListByDynamicAsync(
                dynamic: request.DynamicQuery,
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return IndividualCustomerMapper.ToGetListByDynamicResponse(items);
        }
    }
}

public class GetListByDynamicIndividualCustomerListItemDto : IDto
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}
