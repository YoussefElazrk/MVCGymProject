using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.PL.Data;

namespace MVCGymProject.PL.Controllers;

[Authorize(Policy = AppRoles.AdminOnly)]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var summary = await _dashboardService.GetSummaryAsync(ct);
        return View(summary);
    }
}
