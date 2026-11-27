using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Mediator;
using NArchitecture.Core.Security.Extensions;

namespace WebAPI.Controllers;

public abstract class BaseController : ControllerBase
{
    private IMediator? _mediator;

    protected IMediator Mediator =>
        _mediator ??=
            HttpContext.RequestServices.GetService<IMediator>()
            ?? throw new InvalidOperationException("IMediator cannot be retrieved from request services.");

    protected string GetIpAddress()
    {
        string ipAddress = Request.Headers.ContainsKey("X-Forwarded-For")
            ? Request.Headers["X-Forwarded-For"].ToString()
            : HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString()
                ?? "127.0.0.1";
        return ipAddress;
    }

    protected Guid GetUserIdFromRequest()
    {
        string? userId = HttpContext.User.GetIdClaim();
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidOperationException("User id claim not found in request.");
        return Guid.Parse(userId);
    }
}
