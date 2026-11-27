using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebUI.Models;
using WebUI.Services;

namespace WebUI.Controllers;

[Authorize]
public class DashboardController(IBankingApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        Task<ApiResult<PagedResponse<IndividualCustomerListItemDto>>> indTask = apiClient.GetAsync<
            PagedResponse<IndividualCustomerListItemDto>
        >("api/IndividualCustomers?PageIndex=0&PageSize=1", ct);

        Task<ApiResult<PagedResponse<CorporateCustomerListItemDto>>> corpTask = apiClient.GetAsync<
            PagedResponse<CorporateCustomerListItemDto>
        >("api/CorporateCustomers?PageIndex=0&PageSize=1", ct);

        Task<ApiResult<PagedResponse<CreditTypeDto>>> typesTask = apiClient.GetAsync<PagedResponse<CreditTypeDto>>(
            "api/CreditTypes?PageIndex=0&PageSize=20",
            ct
        );

        Task<ApiResult<PagedResponse<CreditApplicationListItemDto>>> appsTask = apiClient.GetAsync<
            PagedResponse<CreditApplicationListItemDto>
        >("api/CreditApplications?PageIndex=0&PageSize=100", ct);

        await Task.WhenAll(indTask, corpTask, typesTask, appsTask);

        if (indTask.Result.IsUnauthorized || appsTask.Result.IsUnauthorized)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Auth");
        }

        List<CreditApplicationListItemDto> apps = appsTask.Result.Data?.Items ?? [];

        DashboardViewModel vm = new()
        {
            TotalIndividualCustomers = indTask.Result.Data?.Count ?? 0,
            TotalCorporateCustomers = corpTask.Result.Data?.Count ?? 0,
            TotalCreditTypes = typesTask.Result.Data?.Count ?? 0,
            TotalApplications = appsTask.Result.Data?.Count ?? 0,
            PendingApplications = apps.Count(a => a.Status is 1 or 2),
            ApprovedApplications = apps.Count(a => a.Status == 3),
            RejectedApplications = apps.Count(a => a.Status == 4),
            CancelledApplications = apps.Count(a => a.Status == 5),
            TotalApprovedVolume = apps.Where(a => a.Status == 3).Sum(a => a.RequestedAmount),
            RecentApplications = apps.Take(8).ToList(),
            CreditTypes = typesTask.Result.Data?.Items ?? []
        };

        return View(vm);
    }

    [AllowAnonymous]
    public IActionResult Error() => View();
}
