using Application.Features.CreditTypes.Commands.Create;
using Application.Features.CreditTypes.Commands.Delete;
using Application.Features.CreditTypes.Commands.Update;
using Application.Features.CreditTypes.Queries.GetById;
using Application.Features.CreditTypes.Queries.GetList;
using Application.Features.CreditTypes.Queries.GetListByDynamic;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Dynamic;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CreditTypesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCreditTypeResponse>> Add([FromBody] CreateCreditTypeCommand command)
    {
        CreatedCreditTypeResponse response = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCreditTypeResponse>> Update([FromBody] UpdateCreditTypeCommand command)
    {
        UpdatedCreditTypeResponse response = await Mediator.Send(command);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeletedCreditTypeResponse>> Delete([FromRoute] Guid id)
    {
        DeletedCreditTypeResponse response = await Mediator.Send(new DeleteCreditTypeCommand { Id = id });
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetByIdCreditTypeResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCreditTypeResponse response = await Mediator.Send(new GetByIdCreditTypeQuery { Id = id });
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCreditTypeListItemDto>>> GetList(
        [FromQuery] PageRequest pageRequest
    )
    {
        GetListResponse<GetListCreditTypeListItemDto> response = await Mediator.Send(
            new GetListCreditTypeQuery { PageRequest = pageRequest }
        );
        return Ok(response);
    }

    [HttpPost("GetListByDynamic")]
    public async Task<ActionResult<GetListResponse<GetListByDynamicCreditTypeListItemDto>>> GetListByDynamic(
        [FromQuery] PageRequest pageRequest,
        [FromBody] DynamicQuery dynamicQuery
    )
    {
        GetListResponse<GetListByDynamicCreditTypeListItemDto> response = await Mediator.Send(
            new GetListByDynamicCreditTypeQuery { PageRequest = pageRequest, DynamicQuery = dynamicQuery }
        );
        return Ok(response);
    }
}
