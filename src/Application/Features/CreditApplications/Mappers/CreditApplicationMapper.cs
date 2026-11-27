using Application.Features.CreditApplications.Commands.Approve;
using Application.Features.CreditApplications.Commands.Cancel;
using Application.Features.CreditApplications.Commands.Create;
using Application.Features.CreditApplications.Commands.Reject;
using Application.Features.CreditApplications.Queries.GetById;
using Application.Features.CreditApplications.Queries.GetList;
using Application.Features.CreditApplications.Queries.GetListByDynamic;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using Riok.Mapperly.Abstractions;

namespace Application.Features.CreditApplications.Mappers;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class CreditApplicationMapper
{
    public static partial CreatedCreditApplicationResponse ToCreatedResponse(CreditApplication entity);

    [MapProperty(nameof(CreditApplication.Installments), nameof(ApprovedCreditApplicationResponse.Installments))]
    public static partial ApprovedCreditApplicationResponse ToApprovedResponse(CreditApplication entity);

    public static partial RejectedCreditApplicationResponse ToRejectedResponse(CreditApplication entity);
    public static partial CancelledCreditApplicationResponse ToCancelledResponse(CreditApplication entity);

    public static partial CreditInstallmentDto ToInstallmentDto(CreditInstallment entity);

    [MapProperty("Customer.CustomerNumber", nameof(GetByIdCreditApplicationResponse.CustomerNumber))]
    [MapProperty("CreditType.Name", nameof(GetByIdCreditApplicationResponse.CreditTypeName))]
    public static partial GetByIdCreditApplicationResponse ToGetByIdResponse(CreditApplication entity);

    [MapProperty("Customer.CustomerNumber", nameof(GetListCreditApplicationListItemDto.CustomerNumber))]
    [MapProperty("CreditType.Name", nameof(GetListCreditApplicationListItemDto.CreditTypeName))]
    public static partial GetListCreditApplicationListItemDto ToGetListItemDto(CreditApplication entity);

    public static partial GetListResponse<GetListCreditApplicationListItemDto> ToGetListResponse(
        IPaginate<CreditApplication> paginate
    );

    [MapProperty("Customer.CustomerNumber", nameof(GetListByDynamicCreditApplicationListItemDto.CustomerNumber))]
    [MapProperty("CreditType.Name", nameof(GetListByDynamicCreditApplicationListItemDto.CreditTypeName))]
    public static partial GetListByDynamicCreditApplicationListItemDto ToGetListByDynamicItemDto(CreditApplication entity);

    public static partial GetListResponse<GetListByDynamicCreditApplicationListItemDto> ToGetListByDynamicResponse(
        IPaginate<CreditApplication> paginate
    );
}
