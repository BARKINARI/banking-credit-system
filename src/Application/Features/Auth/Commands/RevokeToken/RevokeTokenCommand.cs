using Application.Features.Auth.Mappers;
using Application.Features.Auth.Rules;
using Application.Services.AuthService;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Mediator;

namespace Application.Features.Auth.Commands.RevokeToken;

public class RevokeTokenCommand : IRequest<RevokedTokenResponse>
{
    public string Token { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;

    public class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, RevokedTokenResponse>
    {
        private readonly IAuthService _authService;
        private readonly AuthBusinessRules _authBusinessRules;

        public RevokeTokenCommandHandler(IAuthService authService, AuthBusinessRules authBusinessRules)
        {
            _authService = authService;
            _authBusinessRules = authBusinessRules;
        }

        public async Task<RevokedTokenResponse> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
        {
            Domain.Entities.RefreshToken? refreshToken = await _authService.GetRefreshTokenByToken(request.Token);
            await _authBusinessRules.RefreshTokenShouldBeExists(refreshToken);
            await _authBusinessRules.RefreshTokenShouldBeActive(refreshToken!);

            await _authService.RevokeRefreshToken(refreshToken!, request.IpAddress, reason: "Revoked without replacement");

            return AuthMapper.ToRevokedTokenResponse(refreshToken!);
        }
    }
}

public class RevokedTokenResponse : IResponse
{
    public Guid Id { get; set; }
    public string Token { get; set; } = string.Empty;
}
