using Application.Features.Auth.Commands.Login;
using Application.Features.Auth.Commands.RefreshToken;
using Application.Features.Auth.Commands.Register;
using Application.Features.Auth.Commands.RevokeToken;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using NArchitecture.Core.Application.Dtos;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting("auth")]
public class AuthController(IOptions<AuthSettingsOptions> authSettings) : BaseController
{
    [HttpPost("Login")]
    public async Task<ActionResult<LoggedResponse.LoggedHttpResponse>> Login([FromBody] UserForLoginDto userForLoginDto)
    {
        LoginCommand loginCommand = new() { UserForLoginDto = userForLoginDto, IpAddress = GetIpAddress() };
        LoggedResponse result = await Mediator.Send(loginCommand);

        if (result.RefreshToken is not null)
            SetRefreshTokenToCookie(result.RefreshToken);

        return Ok(result.ToHttpResponse());
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] UserForRegisterDto userForRegisterDto)
    {
        if (!authSettings.Value.AllowSelfRegistration)
            return StatusCode(StatusCodes.Status403Forbidden, new { detail = "Yeni hesap kaydı sistem yöneticisi tarafından kapatılmıştır." });

        RegisterCommand registerCommand = new() { UserForRegisterDto = userForRegisterDto, IpAddress = GetIpAddress() };
        RegisteredResponse result = await Mediator.Send(registerCommand);
        SetRefreshTokenToCookie(result.RefreshToken);

        return Created(uri: string.Empty, result.AccessToken);
    }

    [HttpPost("RefreshToken")]
    public async Task<IActionResult> RefreshToken()
    {
        RefreshTokenCommand refreshTokenCommand = new()
        {
            RefreshToken = GetRefreshTokenFromCookies(),
            IpAddress = GetIpAddress()
        };
        RefreshedTokensResponse result = await Mediator.Send(refreshTokenCommand);
        SetRefreshTokenToCookie(result.RefreshToken);

        return Ok(result.AccessToken);
    }

    [HttpPut("RevokeToken")]
    public async Task<ActionResult<RevokedTokenResponse>> RevokeToken(
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)]
        string? refreshToken
    )
    {
        RevokeTokenCommand revokeTokenCommand = new()
        {
            Token = refreshToken ?? GetRefreshTokenFromCookies(),
            IpAddress = GetIpAddress()
        };
        RevokedTokenResponse result = await Mediator.Send(revokeTokenCommand);
        return Ok(result);
    }

    private string GetRefreshTokenFromCookies() =>
        Request.Cookies["refreshToken"] ?? throw new ArgumentException("Refresh token is not found in request cookies.");

    private void SetRefreshTokenToCookie(RefreshToken refreshToken)
    {
        CookieOptions cookieOptions = new()
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            Expires = new DateTimeOffset(DateTime.SpecifyKind(refreshToken.ExpirationDate, DateTimeKind.Utc)),
            SameSite = SameSiteMode.Strict
        };
        Response.Cookies.Append(key: "refreshToken", refreshToken.Token, cookieOptions);
    }
}
