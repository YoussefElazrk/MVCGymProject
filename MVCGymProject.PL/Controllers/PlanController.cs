using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.PL.Data;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.BLL.Common;

namespace MVCGymProject.PL.Controllers;

[Authorize(Policy = AppRoles.AdminOnly)]
public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index(string? search, bool? isActive, int page = 1,
        CancellationToken ct = default)
    {
        var plans = await _planService.GetPagedAsync(search, isActive, page, PagingDefaults.PageSize, ct);

        return View(new PlanListViewModel
        {
            Search = search,
            IsActive = isActive,
            Plans = plans
        });
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var plan = await _planService.GetDetailsAsync(id, ct);
        if (plan is null)
        {
            return NotFound();
        }

        return View(plan);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _planService.GetForEditAsync(id, ct);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PlanEditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _planService.UpdateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Plan updated.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        var result = await _planService.ToggleActiveAsync(id, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
        }
        else
        {
            TempData["Success"] = "Plan status changed.";
        }

        return RedirectToAction(nameof(Index));
    }
}
