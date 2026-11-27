using Application.Features.IndividualCustomers.Commands.Create;
using Application.Features.IndividualCustomers.Commands.Delete;
using Application.Features.IndividualCustomers.Commands.Update;
using Application.Features.IndividualCustomers.Queries.GetById;
using Application.Features.IndividualCustomers.Queries.GetList;
using Application.Features.IndividualCustomers.Queries.GetListByDynamic;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using Riok.Mapperly.Abstractions;

namespace Application.Features.IndividualCustomers.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class IndividualCustomerMapper
{
    [MapperIgnoreTarget(nameof(IndividualCustomer.Id))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.CustomerNumber))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.CreditScore))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.IsActive))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.CreatedDate))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.UpdatedDate))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.DeletedDate))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.User))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.CreditApplications))]
    public static partial IndividualCustomer ToEntity(CreateIndividualCustomerCommand command);

    public static partial CreatedIndividualCustomerResponse ToCreatedResponse(IndividualCustomer entity);

    [MapperIgnoreTarget(nameof(IndividualCustomer.Id))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.UserId))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.CustomerNumber))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.CreditScore))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.CreatedDate))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.UpdatedDate))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.DeletedDate))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.User))]
    [MapperIgnoreTarget(nameof(IndividualCustomer.CreditApplications))]
    public static partial void UpdateEntity(UpdateIndividualCustomerCommand command, IndividualCustomer entity);

    public static partial UpdatedIndividualCustomerResponse ToUpdatedResponse(IndividualCustomer entity);
    public static partial DeletedIndividualCustomerResponse ToDeletedResponse(IndividualCustomer entity);
    public static partial GetByIdIndividualCustomerResponse ToGetByIdResponse(IndividualCustomer entity);
    public static partial GetListIndividualCustomerListItemDto ToGetListItemDto(IndividualCustomer entity);
    public static partial GetListResponse<GetListIndividualCustomerListItemDto> ToGetListResponse(
        IPaginate<IndividualCustomer> paginate
    );

    public static partial GetListByDynamicIndividualCustomerListItemDto ToGetListByDynamicItemDto(IndividualCustomer entity);
    public static partial GetListResponse<GetListByDynamicIndividualCustomerListItemDto> ToGetListByDynamicResponse(
        IPaginate<IndividualCustomer> paginate
    );
}
