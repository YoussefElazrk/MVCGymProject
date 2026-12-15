using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.PL.Data;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.BLL.Common;
using MVCGymProject.DAL.Models.Enums;

namespace MVCGymProject.PL.Controllers;

[Authorize(Policy = AppRoles.AdminOnly)]
public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index(string? search, Specialty? specialty, int page = 1,
        CancellationToken ct = default)
    {
        var trainers = await _trainerService.GetPagedAsync(search, specialty, page, PagingDefaults.PageSize, ct);

        return View(new TrainerListViewModel
        {
            Search = search,
            Specialty = specialty,
            Trainers = trainers
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new TrainerCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTrainer(TrainerCreateViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", model);
        }

        var result = await _trainerService.CreateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View("Create", model);
        }

        TempData["Success"] = $"{model.Name} was added to the team.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var trainer = await _trainerService.GetDetailsAsync(id, ct);
        if (trainer is null)
        {
            return NotFound();
        }

        return View(trainer);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _trainerService.GetForEditAsync(id, ct);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TrainerEditViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _trainerService.UpdateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = "Trainer updated.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var trainer = await _trainerService.GetForDeleteAsync(id, ct);
        if (trainer is null)
        {
            return NotFound();
        }

        return View(trainer);
    }

    [HttpPost]
    [ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var result = await _trainerService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Trainer deleted.";
        return RedirectToAction(nameof(Index));
    }
}
