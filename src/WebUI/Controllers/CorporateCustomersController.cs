using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebUI.Models;
using WebUI.Services;

namespace WebUI.Controllers;

[Authorize]
public class CorporateCustomersController(IBankingApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(int page = 0, CancellationToken ct = default)
    {
        ApiResult<PagedResponse<CorporateCustomerListItemDto>> result = await apiClient.GetAsync<
            PagedResponse<CorporateCustomerListItemDto>
        >($"api/CorporateCustomers?PageIndex={page}&PageSize=10", ct);

        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;

        return View(result.Data ?? new PagedResponse<CorporateCustomerListItemDto>());
    }

    [HttpGet]
    public IActionResult Create() => View(new CorporateCustomerFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CorporateCustomerFormModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<object> result = await apiClient.PostAsync<object, object>(
            "api/CorporateCustomers",
            new
            {
                model.CompanyName,
                model.TaxNumber,
                model.TaxOffice,
                model.AuthorizedPersonName,
                model.FoundationDate,
                model.AnnualRevenue,
                model.PhoneNumber,
                model.Email,
                model.Address
            },
            ct
        );

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Kurumsal müşteri oluşturulamadı.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Kurumsal müşteri başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        ApiResult<CorporateCustomerDetailDto> result = await apiClient.GetAsync<CorporateCustomerDetailDto>(
            $"api/CorporateCustomers/{id}",
            ct
        );

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Kurumsal müşteri bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        CorporateCustomerDetailDto c = result.Data;
        return View(
            new CorporateCustomerFormModel
            {
                Id = c.Id,
                CompanyName = c.CompanyName,
                TaxNumber = c.TaxNumber,
                TaxOffice = c.TaxOffice,
                AuthorizedPersonName = c.AuthorizedPersonName,
                FoundationDate = c.FoundationDate,
                AnnualRevenue = c.AnnualRevenue,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                Address = c.Address,
                IsActive = c.IsActive
            }
        );
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CorporateCustomerFormModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<object> result = await apiClient.PutAsync<object, object>(
            "api/CorporateCustomers",
            new
            {
                model.Id,
                model.CompanyName,
                model.TaxNumber,
                model.TaxOffice,
                model.AuthorizedPersonName,
                model.FoundationDate,
                model.AnnualRevenue,
                model.PhoneNumber,
                model.Email,
                model.Address,
                model.IsActive
            },
            ct
        );

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Güncelleme başarısız.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Kurumsal müşteri güncellendi ve kredi skoru yenilendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        ApiResult<object> result = await apiClient.DeleteAsync<object>($"api/CorporateCustomers/{id}", ct);
        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;
        else
            TempData["SuccessMessage"] = "Kurumsal müşteri silindi.";

        return RedirectToAction(nameof(Index));
    }
}
