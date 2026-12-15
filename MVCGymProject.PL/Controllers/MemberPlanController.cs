using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.PL.Data;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.BLL.Common;

namespace MVCGymProject.PL.Controllers;

/// <summary>
/// Membership management: assigning a plan to a member and cancelling it.
/// </summary>
[Authorize(Policy = AppRoles.AdminOnly)]
public class MemberPlanController : Controller
{
    private readonly IMembershipService _membershipService;

    public MemberPlanController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    public async Task<IActionResult> Index(string? search, string? status, int page = 1,
        CancellationToken ct = default)
    {
        var memberships = await _membershipService.GetPagedAsync(search, status, page, PagingDefaults.PageSize, ct);

        return View(new MembershipListViewModel
        {
            Search = search,
            Status = status,
            Memberships = memberships
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadLookupsAsync(ct);
        return View(new MembershipCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MembershipCreateViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync(ct);
            return View(model);
        }

        var result = await _membershipService.CreateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await LoadLookupsAsync(ct);
            return View(model);
        }

        TempData["Success"] = "Membership created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        var result = await _membershipService.CancelAsync(id, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
        }
        else
        {
            TempData["Success"] = "Membership cancelled.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLookupsAsync(CancellationToken ct)
    {
        var lookups = await _membershipService.GetFormLookupsAsync(ct);

        ViewBag.Members = new SelectList(lookups.Members, nameof(MemberDto.Id), nameof(MemberDto.Name));
        ViewBag.Plans = new SelectList(
            lookups.Plans.Select(p => new { p.Id, Label = $"{p.Name} - {p.DurationDays} days - {p.Price:N2} EGP" }),
            "Id", "Label");
    }
}
