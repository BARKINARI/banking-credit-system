using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebUI.Models;
using WebUI.Services;

namespace WebUI.Controllers;

[Authorize]
public class CreditTypesController(IBankingApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(int page = 0, CancellationToken ct = default)
    {
        ApiResult<PagedResponse<CreditTypeDto>> result = await apiClient.GetAsync<PagedResponse<CreditTypeDto>>(
            $"api/CreditTypes?PageIndex={page}&PageSize=15",
            ct
        );

        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;

        return View(result.Data ?? new PagedResponse<CreditTypeDto>());
    }

    [HttpGet]
    public IActionResult Create() => View(new CreditTypeFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreditTypeFormModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<object> result = await apiClient.PostAsync<object, object>("api/CreditTypes", model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Kredi türü oluşturulamadı.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Kredi türü başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        ApiResult<CreditTypeDto> result = await apiClient.GetAsync<CreditTypeDto>($"api/CreditTypes/{id}", ct);
        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Kredi türü bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        CreditTypeDto c = result.Data;
        return View(
            new CreditTypeFormModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                CustomerType = c.CustomerType,
                MinAmount = c.MinAmount,
                MaxAmount = c.MaxAmount,
                MinTermMonths = c.MinTermMonths,
                MaxTermMonths = c.MaxTermMonths,
                BaseInterestRate = c.BaseInterestRate,
                MinCreditScore = c.MinCreditScore,
                IsActive = c.IsActive
            }
        );
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CreditTypeFormModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<object> result = await apiClient.PutAsync<object, object>("api/CreditTypes", model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Kredi türü güncellenemedi.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Kredi türü güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        ApiResult<object> result = await apiClient.DeleteAsync<object>($"api/CreditTypes/{id}", ct);
        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;
        else
            TempData["SuccessMessage"] = "Kredi türü silindi.";

        return RedirectToAction(nameof(Index));
    }
}
