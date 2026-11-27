using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebUI.Models;
using WebUI.Services;

namespace WebUI.Controllers;

[Authorize]
public class CreditApplicationsController(IBankingApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(int page = 0, CancellationToken ct = default)
    {
        ApiResult<PagedResponse<CreditApplicationListItemDto>> result = await apiClient.GetAsync<
            PagedResponse<CreditApplicationListItemDto>
        >($"api/CreditApplications?PageIndex={page}&PageSize=15", ct);

        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;

        return View(result.Data ?? new PagedResponse<CreditApplicationListItemDto>());
    }

    [HttpGet]
    public async Task<IActionResult> Calculate(CancellationToken ct)
    {
        List<CreditTypeDto> creditTypes = await LoadCreditTypesAsync(ct);
        CalculateCreditViewModel model = new()
        {
            CreditTypes = creditTypes,
            CreditTypeId = creditTypes.FirstOrDefault()?.Id ?? Guid.Empty
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calculate(CalculateCreditViewModel model, CancellationToken ct)
    {
        model.CreditTypes = await LoadCreditTypesAsync(ct);
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<CalculateCreditResultDto> result = await apiClient.PostAsync<object, CalculateCreditResultDto>(
            "api/CreditApplications/Calculate",
            new
            {
                model.CreditTypeId,
                model.RequestedAmount,
                model.RequestedTermMonths,
                model.CreditScore
            },
            ct
        );

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Hesaplama yapılamadı.");
            return View(model);
        }

        model.Result = result.Data;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Apply(CancellationToken ct)
    {
        ApplyCreditViewModel model = new();
        await PopulateApplyDropdownsAsync(model, ct);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(ApplyCreditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await PopulateApplyDropdownsAsync(model, ct);
            return View(model);
        }

        ApiResult<CreditApplicationDetailDto> result = await apiClient.PostAsync<object, CreditApplicationDetailDto>(
            "api/CreditApplications",
            new
            {
                model.CustomerId,
                model.CreditTypeId,
                model.RequestedAmount,
                model.RequestedTermMonths
            },
            ct
        );

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Kredi başvurusu oluşturulamadı.");
            await PopulateApplyDropdownsAsync(model, ct);
            return View(model);
        }

        TempData["SuccessMessage"] = "Kredi başvurusu başarıyla oluşturuldu.";
        return result.Data is not null
            ? RedirectToAction(nameof(Details), new { id = result.Data.Id })
            : RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        ApiResult<CreditApplicationDetailDto> result = await apiClient.GetAsync<CreditApplicationDetailDto>(
            $"api/CreditApplications/{id}",
            ct
        );

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Başvuru bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
    {
        ApiResult<object> result = await apiClient.PostAsync<object>($"api/CreditApplications/{id}/Approve", ct);
        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;
        else
            TempData["SuccessMessage"] = "Başvuru onaylandı ve ödeme taksit planı oluşturuldu.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(Guid id, string rejectionReason, CancellationToken ct)
    {
        ApiResult<object> result = await apiClient.PostAsync<object, object>(
            $"api/CreditApplications/{id}/Reject",
            new { rejectionReason },
            ct
        );
        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;
        else
            TempData["SuccessMessage"] = "Başvuru reddedildi.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        ApiResult<object> result = await apiClient.PostAsync<object>($"api/CreditApplications/{id}/Cancel", ct);
        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;
        else
            TempData["SuccessMessage"] = "Başvuru iptal edildi.";

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<List<CreditTypeDto>> LoadCreditTypesAsync(CancellationToken ct)
    {
        ApiResult<PagedResponse<CreditTypeDto>> res = await apiClient.GetAsync<PagedResponse<CreditTypeDto>>(
            "api/CreditTypes?PageIndex=0&PageSize=50",
            ct
        );
        return res.Data?.Items.Where(c => c.IsActive).ToList() ?? [];
    }

    private async Task PopulateApplyDropdownsAsync(ApplyCreditViewModel model, CancellationToken ct)
    {
        Task<ApiResult<PagedResponse<IndividualCustomerListItemDto>>> indTask = apiClient.GetAsync<
            PagedResponse<IndividualCustomerListItemDto>
        >("api/IndividualCustomers?PageIndex=0&PageSize=100", ct);

        Task<ApiResult<PagedResponse<CorporateCustomerListItemDto>>> corpTask = apiClient.GetAsync<
            PagedResponse<CorporateCustomerListItemDto>
        >("api/CorporateCustomers?PageIndex=0&PageSize=100", ct);

        Task<List<CreditTypeDto>> typesTask = LoadCreditTypesAsync(ct);

        await Task.WhenAll(indTask, corpTask, typesTask);

        List<CustomerSelectOption> options = [];
        foreach (IndividualCustomerListItemDto c in indTask.Result.Data?.Items.Where(x => x.IsActive) ?? [])
        {
            options.Add(
                new CustomerSelectOption(c.Id, $"[Bireysel] {c.FirstName} {c.LastName} ({c.CustomerNumber} | Skor: {c.CreditScore})")
            );
        }

        foreach (CorporateCustomerListItemDto c in corpTask.Result.Data?.Items.Where(x => x.IsActive) ?? [])
        {
            options.Add(
                new CustomerSelectOption(c.Id, $"[Kurumsal] {c.CompanyName} ({c.CustomerNumber} | Skor: {c.CreditScore})")
            );
        }

        model.Customers = options;
        model.CreditTypes = typesTask.Result;
    }
}
