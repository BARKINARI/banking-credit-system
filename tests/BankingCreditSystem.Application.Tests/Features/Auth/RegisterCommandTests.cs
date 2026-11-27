using Application.Features.Auth.Commands.Register;
using Application.Services.AuthService;
using Application.Services.UsersService;
using Domain.Entities;
using Moq;
using NArchitecture.Core.Application.Dtos;
using NArchitecture.Core.Security.JWT;
using Xunit;

namespace BankingCreditSystem.Application.Tests.Features.Auth;

public class RegisterCommandTests
{
    [Fact]
    public async Task Handle_ShouldUseUserServiceWithNormalizedEmailAndReturnTokens()
    {
        Mock<IUserService> userServiceMock = new();
        Mock<IAuthService> authServiceMock = new();

        userServiceMock
            .Setup(s => s.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);
        authServiceMock
            .Setup(s => s.CreateAccessToken(It.IsAny<User>()))
            .ReturnsAsync(new AccessToken { Token = "jwt-token", ExpirationDate = DateTime.UtcNow.AddHours(1) });
        authServiceMock
            .Setup(s => s.CreateRefreshToken(It.IsAny<User>(), It.IsAny<string>()))
            .ReturnsAsync(new RefreshToken { Token = "refresh-token", ExpirationDate = DateTime.UtcNow.AddDays(7) });
        authServiceMock
            .Setup(s => s.AddRefreshToken(It.IsAny<RefreshToken>()))
            .ReturnsAsync((RefreshToken rt) => rt);

        var handler = new RegisterCommand.RegisterCommandHandler(userServiceMock.Object, authServiceMock.Object);

        RegisteredResponse response = await handler.Handle(
            new RegisterCommand
            {
                UserForRegisterDto = new UserForRegisterDto
                {
                    Email = "  TestUser@Bank.COM ",
                    Password = "Password123!"
                },
                IpAddress = "127.0.0.1"
            },
            CancellationToken.None
        );

        Assert.Equal("jwt-token", response.AccessToken.Token);
        Assert.Equal("refresh-token", response.RefreshToken.Token);
        userServiceMock.Verify(
            s => s.AddAsync(It.Is<User>(u => u.Email == "testuser@bank.com" && u.PasswordHash.Length > 0)),
            Times.Once
        );
    }
}
