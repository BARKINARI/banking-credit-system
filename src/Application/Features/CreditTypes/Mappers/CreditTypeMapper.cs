using Application.Features.CreditTypes.Commands.Create;
using Application.Features.CreditTypes.Commands.Delete;
using Application.Features.CreditTypes.Commands.Update;
using Application.Features.CreditTypes.Queries.GetById;
using Application.Features.CreditTypes.Queries.GetList;
using Application.Features.CreditTypes.Queries.GetListByDynamic;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using Riok.Mapperly.Abstractions;

namespace Application.Features.CreditTypes.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class CreditTypeMapper
{
    [MapperIgnoreTarget(nameof(CreditType.Id))]
    [MapperIgnoreTarget(nameof(CreditType.CreatedDate))]
    [MapperIgnoreTarget(nameof(CreditType.UpdatedDate))]
    [MapperIgnoreTarget(nameof(CreditType.DeletedDate))]
    [MapperIgnoreTarget(nameof(CreditType.CreditApplications))]
    public static partial CreditType ToEntity(CreateCreditTypeCommand command);

    public static partial CreatedCreditTypeResponse ToCreatedResponse(CreditType entity);

    [MapperIgnoreTarget(nameof(CreditType.Id))]
    [MapperIgnoreTarget(nameof(CreditType.CreatedDate))]
    [MapperIgnoreTarget(nameof(CreditType.UpdatedDate))]
    [MapperIgnoreTarget(nameof(CreditType.DeletedDate))]
    [MapperIgnoreTarget(nameof(CreditType.CreditApplications))]
    public static partial void UpdateEntity(UpdateCreditTypeCommand command, CreditType entity);

    public static partial UpdatedCreditTypeResponse ToUpdatedResponse(CreditType entity);
    public static partial DeletedCreditTypeResponse ToDeletedResponse(CreditType entity);
    public static partial GetByIdCreditTypeResponse ToGetByIdResponse(CreditType entity);
    public static partial GetListCreditTypeListItemDto ToGetListItemDto(CreditType entity);
    public static partial GetListResponse<GetListCreditTypeListItemDto> ToGetListResponse(IPaginate<CreditType> paginate);
    public static partial GetListByDynamicCreditTypeListItemDto ToGetListByDynamicItemDto(CreditType entity);
    public static partial GetListResponse<GetListByDynamicCreditTypeListItemDto> ToGetListByDynamicResponse(
        IPaginate<CreditType> paginate
    );
}
