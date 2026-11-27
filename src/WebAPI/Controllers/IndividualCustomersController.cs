using Application.Features.IndividualCustomers.Commands.Create;
using Application.Features.IndividualCustomers.Commands.Delete;
using Application.Features.IndividualCustomers.Commands.Update;
using Application.Features.IndividualCustomers.Queries.GetById;
using Application.Features.IndividualCustomers.Queries.GetList;
using Application.Features.IndividualCustomers.Queries.GetListByDynamic;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Dynamic;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class IndividualCustomersController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedIndividualCustomerResponse>> Add(
        [FromBody] CreateIndividualCustomerCommand command
    )
    {
        CreatedIndividualCustomerResponse response = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedIndividualCustomerResponse>> Update(
        [FromBody] UpdateIndividualCustomerCommand command
    )
    {
        UpdatedIndividualCustomerResponse response = await Mediator.Send(command);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeletedIndividualCustomerResponse>> Delete([FromRoute] Guid id)
    {
        DeletedIndividualCustomerResponse response = await Mediator.Send(new DeleteIndividualCustomerCommand { Id = id });
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetByIdIndividualCustomerResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdIndividualCustomerResponse response = await Mediator.Send(new GetByIdIndividualCustomerQuery { Id = id });
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListIndividualCustomerListItemDto>>> GetList(
        [FromQuery] PageRequest pageRequest
    )
    {
        GetListResponse<GetListIndividualCustomerListItemDto> response = await Mediator.Send(
            new GetListIndividualCustomerQuery { PageRequest = pageRequest }
        );
        return Ok(response);
    }

    [HttpPost("GetListByDynamic")]
    public async Task<ActionResult<GetListResponse<GetListByDynamicIndividualCustomerListItemDto>>> GetListByDynamic(
        [FromQuery] PageRequest pageRequest,
        [FromBody] DynamicQuery dynamicQuery
    )
    {
        GetListResponse<GetListByDynamicIndividualCustomerListItemDto> response = await Mediator.Send(
            new GetListByDynamicIndividualCustomerQuery { PageRequest = pageRequest, DynamicQuery = dynamicQuery }
        );
        return Ok(response);
    }
}
