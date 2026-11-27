using Application.Features.Users.Queries.GetById;
using Application.Features.Users.Queries.GetList;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using Riok.Mapperly.Abstractions;

namespace Application.Features.Users.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class UserMapper
{
    public static partial GetByIdUserResponse ToGetByIdResponse(User entity);
    public static partial GetListUserListItemDto ToGetListItemDto(User entity);
    public static partial GetListResponse<GetListUserListItemDto> ToGetListResponse(IPaginate<User> paginate);
}
