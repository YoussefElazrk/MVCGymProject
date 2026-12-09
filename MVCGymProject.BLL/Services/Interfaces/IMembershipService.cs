using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface IMembershipService
{
    Task<PagedResult<MembershipDto>> GetPagedAsync(string? search = null, string? status = null,
        int page = 1, int pageSize = PagingDefaults.PageSize, CancellationToken ct = default);
    Task<MembershipDto?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<MembershipFormLookupsDto> GetFormLookupsAsync(CancellationToken ct = default);
    Task<Result> CreateAsync(MembershipCreateViewModel model, CancellationToken ct = default);
    Task<Result> CancelAsync(int id, CancellationToken ct = default);
}
