using Application.Features.CorporateCustomers.Commands.Create;
using Application.Features.CorporateCustomers.Commands.Delete;
using Application.Features.CorporateCustomers.Commands.Update;
using Application.Features.CorporateCustomers.Queries.GetById;
using Application.Features.CorporateCustomers.Queries.GetList;
using Application.Features.CorporateCustomers.Queries.GetListByDynamic;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Dynamic;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CorporateCustomersController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCorporateCustomerResponse>> Add([FromBody] CreateCorporateCustomerCommand command)
    {
        CreatedCorporateCustomerResponse response = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCorporateCustomerResponse>> Update(
        [FromBody] UpdateCorporateCustomerCommand command
    )
    {
        UpdatedCorporateCustomerResponse response = await Mediator.Send(command);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeletedCorporateCustomerResponse>> Delete([FromRoute] Guid id)
    {
        DeletedCorporateCustomerResponse response = await Mediator.Send(new DeleteCorporateCustomerCommand { Id = id });
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetByIdCorporateCustomerResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCorporateCustomerResponse response = await Mediator.Send(new GetByIdCorporateCustomerQuery { Id = id });
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCorporateCustomerListItemDto>>> GetList(
        [FromQuery] PageRequest pageRequest
    )
    {
        GetListResponse<GetListCorporateCustomerListItemDto> response = await Mediator.Send(
            new GetListCorporateCustomerQuery { PageRequest = pageRequest }
        );
        return Ok(response);
    }

    [HttpPost("GetListByDynamic")]
    public async Task<ActionResult<GetListResponse<GetListByDynamicCorporateCustomerListItemDto>>> GetListByDynamic(
        [FromQuery] PageRequest pageRequest,
        [FromBody] DynamicQuery dynamicQuery
    )
    {
        GetListResponse<GetListByDynamicCorporateCustomerListItemDto> response = await Mediator.Send(
            new GetListByDynamicCorporateCustomerQuery { PageRequest = pageRequest, DynamicQuery = dynamicQuery }
        );
        return Ok(response);
    }
}
