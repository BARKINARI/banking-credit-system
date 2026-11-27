using Domain.Entities;

namespace Application.Services.AuthenticatorService;

public interface IAuthenticatorService
{
    Task<EmailAuthenticator> CreateEmailAuthenticator(User user);
    Task<OtpAuthenticator> CreateOtpAuthenticator(User user);
    Task<string> ConvertSecretKeyToString(byte[] secretKey);
    Task SendAuthenticatorCode(User user);
    Task VerifyAuthenticatorCode(User user, string authenticatorCode);
}
