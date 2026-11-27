using Application.Features.OperationClaims.Commands.Create;
using Application.Features.OperationClaims.Queries.GetList;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OperationClaimsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedOperationClaimResponse>> Add([FromBody] CreateOperationClaimCommand command)
    {
        CreatedOperationClaimResponse response = await Mediator.Send(command);
        return Created(uri: string.Empty, response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListOperationClaimListItemDto>>> GetList(
        [FromQuery] PageRequest pageRequest
    )
    {
        GetListResponse<GetListOperationClaimListItemDto> response = await Mediator.Send(
            new GetListOperationClaimQuery { PageRequest = pageRequest }
        );
        return Ok(response);
    }
}
