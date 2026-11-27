using Application.Features.CreditApplications.Commands.Approve;
using Application.Features.CreditApplications.Commands.Cancel;
using Application.Features.CreditApplications.Commands.Create;
using Application.Features.CreditApplications.Commands.Reject;
using Application.Features.CreditApplications.Queries.Calculate;
using Application.Features.CreditApplications.Queries.GetById;
using Application.Features.CreditApplications.Queries.GetList;
using Application.Features.CreditApplications.Queries.GetListByDynamic;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Dynamic;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CreditApplicationsController : BaseController
{
    [HttpPost("Calculate")]
    public async Task<ActionResult<CalculateCreditResponse>> Calculate([FromBody] CalculateCreditQuery query)
    {
        CalculateCreditResponse response = await Mediator.Send(query);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<CreatedCreditApplicationResponse>> Apply(
        [FromBody] CreateCreditApplicationCommand command
    )
    {
        CreatedCreditApplicationResponse response = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPost("{id:guid}/Approve")]
    public async Task<ActionResult<ApprovedCreditApplicationResponse>> Approve([FromRoute] Guid id)
    {
        ApprovedCreditApplicationResponse response = await Mediator.Send(new ApproveCreditApplicationCommand { Id = id });
        return Ok(response);
    }

    [HttpPost("{id:guid}/Reject")]
    public async Task<ActionResult<RejectedCreditApplicationResponse>> Reject(
        [FromRoute] Guid id,
        [FromBody] RejectCreditApplicationRequest request
    )
    {
        RejectedCreditApplicationResponse response = await Mediator.Send(
            new RejectCreditApplicationCommand { Id = id, RejectionReason = request.RejectionReason }
        );
        return Ok(response);
    }

    [HttpPost("{id:guid}/Cancel")]
    public async Task<ActionResult<CancelledCreditApplicationResponse>> Cancel([FromRoute] Guid id)
    {
        CancelledCreditApplicationResponse response = await Mediator.Send(new CancelCreditApplicationCommand { Id = id });
        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetByIdCreditApplicationResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCreditApplicationResponse response = await Mediator.Send(new GetByIdCreditApplicationQuery { Id = id });
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCreditApplicationListItemDto>>> GetList(
        [FromQuery] PageRequest pageRequest
    )
    {
        GetListResponse<GetListCreditApplicationListItemDto> response = await Mediator.Send(
            new GetListCreditApplicationQuery { PageRequest = pageRequest }
        );
        return Ok(response);
    }

    [HttpPost("GetListByDynamic")]
    public async Task<ActionResult<GetListResponse<GetListByDynamicCreditApplicationListItemDto>>> GetListByDynamic(
        [FromQuery] PageRequest pageRequest,
        [FromBody] DynamicQuery dynamicQuery
    )
    {
        GetListResponse<GetListByDynamicCreditApplicationListItemDto> response = await Mediator.Send(
            new GetListByDynamicCreditApplicationQuery { PageRequest = pageRequest, DynamicQuery = dynamicQuery }
        );
        return Ok(response);
    }
}

public sealed record RejectCreditApplicationRequest(string RejectionReason);
