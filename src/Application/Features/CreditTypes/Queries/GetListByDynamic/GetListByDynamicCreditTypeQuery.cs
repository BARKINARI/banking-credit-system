using Application.Features.CreditTypes.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Dynamic;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CreditTypes.Queries.GetListByDynamic;

public class GetListByDynamicCreditTypeQuery : IRequest<GetListResponse<GetListByDynamicCreditTypeListItemDto>>
{
    public PageRequest PageRequest { get; set; } = new();
    public DynamicQuery DynamicQuery { get; set; } = new();

    public class GetListByDynamicCreditTypeQueryHandler
        : IRequestHandler<GetListByDynamicCreditTypeQuery, GetListResponse<GetListByDynamicCreditTypeListItemDto>>
    {
        private readonly ICreditTypeRepository _repository;

        public GetListByDynamicCreditTypeQueryHandler(ICreditTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListByDynamicCreditTypeListItemDto>> Handle(
            GetListByDynamicCreditTypeQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<CreditType> items = await _repository.GetListByDynamicAsync(
                dynamic: request.DynamicQuery,
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return CreditTypeMapper.ToGetListByDynamicResponse(items);
        }
    }
}

public class GetListByDynamicCreditTypeListItemDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public int MinCreditScore { get; set; }
    public bool IsActive { get; set; }
}
