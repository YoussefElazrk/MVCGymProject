using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface IPlanService
{
    Task<PagedResult<PlanDto>> GetPagedAsync(string? search = null, bool? isActive = null,
        int page = 1, int pageSize = PagingDefaults.PageSize, CancellationToken ct = default);
    Task<PlanDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<PlanEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<Result> UpdateAsync(PlanEditViewModel model, CancellationToken ct = default);
    Task<Result> ToggleActiveAsync(int id, CancellationToken ct = default);
}
