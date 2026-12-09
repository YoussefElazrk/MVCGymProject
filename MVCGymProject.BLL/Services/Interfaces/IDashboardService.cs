using MVCGymProject.BLL.DTOs;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetSummaryAsync(CancellationToken ct = default);
}
