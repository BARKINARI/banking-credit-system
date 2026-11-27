using Application.Features.UserOperationClaims.Commands.Create;
using Application.Features.UserOperationClaims.Commands.Delete;
using Application.Features.UserOperationClaims.Queries.GetList;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserOperationClaimsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedUserOperationClaimResponse>> Add([FromBody] CreateUserOperationClaimCommand command)
    {
        CreatedUserOperationClaimResponse response = await Mediator.Send(command);
        return Created(uri: string.Empty, response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeletedUserOperationClaimResponse>> Delete([FromRoute] Guid id)
    {
        DeletedUserOperationClaimResponse response = await Mediator.Send(new DeleteUserOperationClaimCommand { Id = id });
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListUserOperationClaimListItemDto>>> GetList(
        [FromQuery] PageRequest pageRequest
    )
    {
        GetListResponse<GetListUserOperationClaimListItemDto> response = await Mediator.Send(
            new GetListUserOperationClaimQuery { PageRequest = pageRequest }
        );
        return Ok(response);
    }
}
