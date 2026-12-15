using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.PL.Data;
using MVCGymProject.BLL.ViewModels;

namespace MVCGymProject.PL.Controllers;

/// <summary>
/// Booking management: booking a member into a session, cancelling a booking
/// and marking attendance.
/// </summary>
[Authorize(Policy = AppRoles.AdminOnly)]
public class MemberSessionController : Controller
{
    private readonly IBookingService _bookingService;

    public MemberSessionController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    public async Task<IActionResult> Index(string? search, CancellationToken ct = default)
    {
        var model = await _bookingService.GetIndexAsync(search, ct);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadLookupsAsync(ct);
        return View(new BookingCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync(ct);
            return View(model);
        }

        var result = await _bookingService.CreateAsync(model, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await LoadLookupsAsync(ct);
            return View(model);
        }

        TempData["Success"] = "Booking created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> GetMembersForUpcomingSession(int id, CancellationToken ct)
    {
        var model = await _bookingService.GetMembersForUpcomingSessionAsync(id, ct);
        if (model is null)
        {
            return NotFound();
        }

        ViewData["SessionState"] = "Upcoming";
        return View("SessionMembers", model);
    }

    public async Task<IActionResult> GetMembersForOngoingSessions(int id, CancellationToken ct)
    {
        var model = await _bookingService.GetMembersForOngoingSessionsAsync(id, ct);
        if (model is null)
        {
            return NotFound();
        }

        ViewData["SessionState"] = "Ongoing";
        return View("SessionMembers", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int memberId, int sessionId, string? returnAction, CancellationToken ct)
    {
        var result = await _bookingService.CancelAsync(memberId, sessionId, ct);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? "Booking cancelled." : result.Error;

        return RedirectToAction(returnAction ?? nameof(Index), new { id = sessionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAttendance(int memberId, int sessionId, CancellationToken ct)
    {
        var result = await _bookingService.MarkAttendanceAsync(memberId, sessionId, ct);
        TempData[result.IsSuccess ? "Success" : "Error"] = result.IsSuccess ? "Attendance marked." : result.Error;

        return RedirectToAction(nameof(GetMembersForOngoingSessions), new { id = sessionId });
    }

    private async Task LoadLookupsAsync(CancellationToken ct)
    {
        var lookups = await _bookingService.GetFormLookupsAsync(ct);

        ViewBag.Members = new SelectList(lookups.Members, nameof(MemberDto.Id), nameof(MemberDto.Name));
        ViewBag.Sessions = new SelectList(
            lookups.Sessions.Select(s => new
            {
                s.Id,
                Label = $"{s.Description} | {s.StartDate:dd MMM yyyy HH:mm} | {s.AvailableSeats} seat(s) left"
            }),
            "Id", "Label");
    }
}
