using Application.Features.UserOperationClaims.Constants;
using Application.Features.UserOperationClaims.Mappers;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.UserOperationClaims.Queries.GetList;

public class GetListUserOperationClaimQuery
    : IRequest<GetListResponse<GetListUserOperationClaimListItemDto>>,
        ISecuredRequest
{
    public PageRequest PageRequest { get; set; } = new();

    public string[] Roles => [UserOperationClaimsOperationClaims.Admin, UserOperationClaimsOperationClaims.Read];

    public class GetListUserOperationClaimQueryHandler
        : IRequestHandler<GetListUserOperationClaimQuery, GetListResponse<GetListUserOperationClaimListItemDto>>
    {
        private readonly IUserOperationClaimRepository _repository;

        public GetListUserOperationClaimQueryHandler(IUserOperationClaimRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetListResponse<GetListUserOperationClaimListItemDto>> Handle(
            GetListUserOperationClaimQuery request,
            CancellationToken cancellationToken
        )
        {
            IPaginate<UserOperationClaim> items = await _repository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                enableTracking: false,
                cancellationToken: cancellationToken
            );

            return UserOperationClaimMapper.ToGetListResponse(items);
        }
    }
}

public class GetListUserOperationClaimListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int OperationClaimId { get; set; }
}
