using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebUI.Models;
using WebUI.Services;

namespace WebUI.Controllers;

[Authorize]
public class UsersController(IBankingApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        Task<ApiResult<PagedResponse<UserListItemDto>>> usersTask = apiClient.GetAsync<PagedResponse<UserListItemDto>>(
            "api/Users?PageIndex=0&PageSize=50",
            ct
        );
        Task<ApiResult<PagedResponse<OperationClaimItemDto>>> claimsTask = apiClient.GetAsync<
            PagedResponse<OperationClaimItemDto>
        >("api/OperationClaims?PageIndex=0&PageSize=100", ct);
        Task<ApiResult<PagedResponse<UserOperationClaimItemDto>>> userClaimsTask = apiClient.GetAsync<
            PagedResponse<UserOperationClaimItemDto>
        >("api/UserOperationClaims?PageIndex=0&PageSize=100", ct);

        await Task.WhenAll(usersTask, claimsTask, userClaimsTask);

        if (!usersTask.Result.IsSuccess)
            TempData["ErrorMessage"] = usersTask.Result.ErrorMessage;

        UsersManagementViewModel vm = new()
        {
            Users = usersTask.Result.Data?.Items ?? [],
            Claims = claimsTask.Result.Data?.Items ?? [],
            UserClaims = userClaimsTask.Result.Data?.Items ?? []
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignClaim(Guid userId, int operationClaimId, CancellationToken ct)
    {
        ApiResult<object> res = await apiClient.PostAsync<object, object>(
            "api/UserOperationClaims",
            new { userId, operationClaimId },
            ct
        );

        if (!res.IsSuccess)
            TempData["ErrorMessage"] = res.ErrorMessage;
        else
            TempData["SuccessMessage"] = "Yetki kullanıcıya atandı.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveClaim(Guid id, CancellationToken ct)
    {
        ApiResult<object> res = await apiClient.DeleteAsync<object>($"api/UserOperationClaims/{id}", ct);
        if (!res.IsSuccess)
            TempData["ErrorMessage"] = res.ErrorMessage;
        else
            TempData["SuccessMessage"] = "Kullanıcı yetkisi kaldırıldı.";

        return RedirectToAction(nameof(Index));
    }
}
