using Application.Features.Users.Queries.GetById;
using Application.Features.Users.Queries.GetList;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : BaseController
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetByIdUserResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdUserResponse response = await Mediator.Send(new GetByIdUserQuery { Id = id });
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListUserListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListResponse<GetListUserListItemDto> response = await Mediator.Send(
            new GetListUserQuery { PageRequest = pageRequest }
        );
        return Ok(response);
    }
}
