using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebUI.Models;
using WebUI.Services;

namespace WebUI.Controllers;

[AllowAnonymous]
public class AuthController(IBankingApiClient apiClient) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<LoginApiResponse> result = await apiClient.PostAsync<object, LoginApiResponse>(
            "api/Auth/Login",
            new { email = model.Email, password = model.Password },
            ct
        );

        if (!result.IsSuccess || string.IsNullOrWhiteSpace(result.Data?.AccessToken?.Token))
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Giriş başarısız.");
            return View(model);
        }

        await SignInUserAsync(result.Data.AccessToken.Token, model.Email, model.RememberMe);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<AccessTokenDto> result = await apiClient.PostAsync<object, AccessTokenDto>(
            "api/Auth/Register",
            new { email = model.Email, password = model.Password },
            ct
        );

        if (!result.IsSuccess || string.IsNullOrWhiteSpace(result.Data?.Token))
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Kayıt işlemi başarısız.");
            return View(model);
        }

        await SignInUserAsync(result.Data.Token, model.Email, rememberMe: false);
        TempData["SuccessMessage"] = "Hesabınız başarıyla oluşturuldu.";
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private async Task SignInUserAsync(string jwtToken, string email, bool rememberMe)
    {
        List<Claim> claims = JwtClaimParser.ParseClaims(jwtToken, email);
        ClaimsIdentity identity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        ClaimsPrincipal principal = new(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
            }
        );
    }
}
