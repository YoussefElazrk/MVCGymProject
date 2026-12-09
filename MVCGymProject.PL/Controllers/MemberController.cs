using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.BLL.Common;
using MVCGymProject.DAL.Models.Enums;
using MVCGymProject.PL.Data;

namespace MVCGymProject.PL.Controllers;

[Authorize(Policy = AppRoles.AdminOnly)]
public class MemberController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IWebHostEnvironment _environment;

    public MemberController(IMemberService memberService, IWebHostEnvironment environment)
    {
        _memberService = memberService;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? search, Gender? gender, bool? hasActiveMembership,
        int page = 1, CancellationToken ct = default)
    {
        var members = await _memberService.GetPagedAsync(search, gender, hasActiveMembership, page, PagingDefaults.PageSize, ct);

        return View(new MemberListViewModel
        {
            Search = search,
            Gender = gender,
            HasActiveMembership = hasActiveMembership,
            Members = members
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MemberCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMember(MemberCreateViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", model);
        }

        var (photoUrl, photoError) = await MemberPhotoStorage.SaveAsync(Request.Form.Files.GetFile("Photo"), _environment);
        if (photoError is not null)
        {
            ModelState.AddModelError("Photo", photoError);
            return View("Create", model);
        }

        if (photoUrl is not null)
        {
            model.PhotoUrl = photoUrl;
        }

        var result = await _memberService.CreateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View("Create", model);
        }

        TempData["Success"] = $"{model.Name} was registered.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
    {
        var member = await _memberService.GetDetailsAsync(id, ct);
        if (member is null)
        {
            return NotFound();
        }

        return View(member);
    }

    public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
    {
        var healthRecord = await _memberService.GetHealthRecordAsync(id, ct);
        if (healthRecord is null)
        {
            return NotFound();
        }

        var member = await _memberService.GetDetailsAsync(id, ct);
        ViewData["MemberName"] = member?.Name ?? "Member";

        return View(healthRecord);
    }

    [HttpGet]
    public async Task<IActionResult> MemberEdit(int id, CancellationToken ct)
    {
        var model = await _memberService.GetForEditAsync(id, ct);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MemberEdit(MemberEditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (photoUrl, photoError) = await MemberPhotoStorage.SaveAsync(Request.Form.Files.GetFile("Photo"), _environment);
        if (photoError is not null)
        {
            ModelState.AddModelError("Photo", photoError);
            return View(model);
        }

        if (photoUrl is not null)
        {
            model.PhotoUrl = photoUrl;
        }

        var result = await _memberService.UpdateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Member updated.";
        return RedirectToAction(nameof(MemberDetails), new { id = model.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var member = await _memberService.GetForDeleteAsync(id, ct);
        if (member is null)
        {
            return NotFound();
        }

        return View(member);
    }

    [HttpPost]
    [ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _memberService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Member deleted.";
        return RedirectToAction(nameof(Index));
    }
}
