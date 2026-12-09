using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.PL.Data;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.BLL.Common;

namespace MVCGymProject.PL.Controllers;

[Authorize(Policy = AppRoles.AdminOnly)]
public class SessionController : Controller
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, string? status,
        int page = 1, CancellationToken ct = default)
    {
        var sessions = await _sessionService.GetPagedAsync(search, categoryId, status, page, PagingDefaults.PageSize, ct);
        var lookups = await _sessionService.GetFormLookupsAsync(ct);

        return View(new SessionListViewModel
        {
            Search = search,
            CategoryId = categoryId,
            Status = status,
            Categories = lookups.Categories.ToList(),
            Sessions = sessions
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadLookupsAsync(ct);
        return View(new SessionCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SessionCreateViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync(ct);
            return View(model);
        }

        var result = await _sessionService.CreateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await LoadLookupsAsync(ct);
            return View(model);
        }

        TempData["Success"] = "Session scheduled.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var session = await _sessionService.GetDetailsAsync(id, ct);
        if (session is null)
        {
            return NotFound();
        }

        return View(session);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _sessionService.GetForEditAsync(id, ct);
        if (model is null)
        {
            return NotFound();
        }

        await LoadLookupsAsync(ct);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SessionEditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync(ct);
            return View(model);
        }

        var result = await _sessionService.UpdateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await LoadLookupsAsync(ct);
            return View(model);
        }

        TempData["Success"] = "Session updated.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var session = await _sessionService.GetForDeleteAsync(id, ct);
        if (session is null)
        {
            return NotFound();
        }

        return View(session);
    }

    [HttpPost]
    [ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _sessionService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Session deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLookupsAsync(CancellationToken ct)
    {
        var lookups = await _sessionService.GetFormLookupsAsync(ct);

        ViewBag.Trainers = new SelectList(lookups.Trainers, nameof(TrainerDto.Id), nameof(TrainerDto.Name));
        ViewBag.Categories = new SelectList(lookups.Categories, nameof(CategoryDto.Id), nameof(CategoryDto.CategoryName));
    }
}
