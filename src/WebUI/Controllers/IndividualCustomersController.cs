using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebUI.Models;
using WebUI.Services;

namespace WebUI.Controllers;

[Authorize]
public class IndividualCustomersController(IBankingApiClient apiClient) : Controller
{
    public async Task<IActionResult> Index(int page = 0, CancellationToken ct = default)
    {
        ApiResult<PagedResponse<IndividualCustomerListItemDto>> result = await apiClient.GetAsync<
            PagedResponse<IndividualCustomerListItemDto>
        >($"api/IndividualCustomers?PageIndex={page}&PageSize=10", ct);

        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;

        return View(result.Data ?? new PagedResponse<IndividualCustomerListItemDto>());
    }

    [HttpGet]
    public IActionResult Create() => View(new IndividualCustomerFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IndividualCustomerFormModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<object> result = await apiClient.PostAsync<object, object>(
            "api/IndividualCustomers",
            new
            {
                model.FirstName,
                model.LastName,
                model.NationalIdentity,
                model.DateOfBirth,
                model.MonthlyIncome,
                model.PhoneNumber,
                model.Email,
                model.Address
            },
            ct
        );

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Bireysel müşteri oluşturulamadı.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Bireysel müşteri başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        ApiResult<IndividualCustomerDetailDto> result = await apiClient.GetAsync<IndividualCustomerDetailDto>(
            $"api/IndividualCustomers/{id}",
            ct
        );

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Müşteri bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        IndividualCustomerDetailDto c = result.Data;
        return View(
            new IndividualCustomerFormModel
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                NationalIdentity = c.NationalIdentity,
                DateOfBirth = c.DateOfBirth,
                MonthlyIncome = c.MonthlyIncome,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                Address = c.Address,
                IsActive = c.IsActive
            }
        );
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(IndividualCustomerFormModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        ApiResult<object> result = await apiClient.PutAsync<object, object>(
            "api/IndividualCustomers",
            new
            {
                model.Id,
                model.FirstName,
                model.LastName,
                model.NationalIdentity,
                model.DateOfBirth,
                model.MonthlyIncome,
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

        TempData["SuccessMessage"] = "Bireysel müşteri güncellendi ve kredi skoru yenilendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        ApiResult<object> result = await apiClient.DeleteAsync<object>($"api/IndividualCustomers/{id}", ct);
        if (!result.IsSuccess)
            TempData["ErrorMessage"] = result.ErrorMessage;
        else
            TempData["SuccessMessage"] = "Bireysel müşteri silindi.";

        return RedirectToAction(nameof(Index));
    }
}
