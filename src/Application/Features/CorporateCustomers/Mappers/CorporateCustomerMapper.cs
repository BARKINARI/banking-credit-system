using Application.Features.CorporateCustomers.Commands.Create;
using Application.Features.CorporateCustomers.Commands.Delete;
using Application.Features.CorporateCustomers.Commands.Update;
using Application.Features.CorporateCustomers.Queries.GetById;
using Application.Features.CorporateCustomers.Queries.GetList;
using Application.Features.CorporateCustomers.Queries.GetListByDynamic;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using Riok.Mapperly.Abstractions;

namespace Application.Features.CorporateCustomers.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class CorporateCustomerMapper
{
    [MapperIgnoreTarget(nameof(CorporateCustomer.Id))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.CustomerNumber))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.CreditScore))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.IsActive))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.CreatedDate))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.UpdatedDate))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.DeletedDate))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.User))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.CreditApplications))]
    public static partial CorporateCustomer ToEntity(CreateCorporateCustomerCommand command);

    public static partial CreatedCorporateCustomerResponse ToCreatedResponse(CorporateCustomer entity);

    [MapperIgnoreTarget(nameof(CorporateCustomer.Id))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.UserId))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.CustomerNumber))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.CreditScore))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.CreatedDate))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.UpdatedDate))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.DeletedDate))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.User))]
    [MapperIgnoreTarget(nameof(CorporateCustomer.CreditApplications))]
    public static partial void UpdateEntity(UpdateCorporateCustomerCommand command, CorporateCustomer entity);

    public static partial UpdatedCorporateCustomerResponse ToUpdatedResponse(CorporateCustomer entity);
    public static partial DeletedCorporateCustomerResponse ToDeletedResponse(CorporateCustomer entity);
    public static partial GetByIdCorporateCustomerResponse ToGetByIdResponse(CorporateCustomer entity);
    public static partial GetListCorporateCustomerListItemDto ToGetListItemDto(CorporateCustomer entity);
    public static partial GetListResponse<GetListCorporateCustomerListItemDto> ToGetListResponse(
        IPaginate<CorporateCustomer> paginate
    );

    public static partial GetListByDynamicCorporateCustomerListItemDto ToGetListByDynamicItemDto(CorporateCustomer entity);
    public static partial GetListResponse<GetListByDynamicCorporateCustomerListItemDto> ToGetListByDynamicResponse(
        IPaginate<CorporateCustomer> paginate
    );
}
