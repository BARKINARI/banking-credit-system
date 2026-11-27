using Application.Features.CreditTypes.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using Domain.Enums;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.CreditTypes.Queries.GetList;

public class GetListCreditTypeQuery : IRequest<GetListResponse<GetListCreditTypeListItemDto>>, ICachableRequest
{
    public PageRequest PageRequest { get; set; } = new();

    public bool BypassCache { get; }
    public string CacheKey => $"GetListCreditTypes({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCreditTypes";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCreditTypeQueryHandler
        : IRequestHandler<GetListCreditTypeQuery, GetListResponse<GetListCreditTypeListItemDto>>
    {
        private readonly ICreditTypeRepository _repository;

        public GetListCreditTypeQueryHandler(ICreditTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListCreditTypeListItemDto>> Handle(
            GetListCreditTypeQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<CreditType> items = await _repository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return CreditTypeMapper.ToGetListResponse(items);
        }
    }
}

public class GetListCreditTypeListItemDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public int MinCreditScore { get; set; }
    public bool IsActive { get; set; }
}
