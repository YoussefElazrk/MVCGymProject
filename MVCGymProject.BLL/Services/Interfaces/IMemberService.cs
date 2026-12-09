using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;

using MVCGymProject.DAL.Models.Enums;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface IMemberService
{
    Task<PagedResult<MemberDto>> GetPagedAsync(string? search = null, Gender? gender = null,
        bool? hasActiveMembership = null, int page = 1, int pageSize = PagingDefaults.PageSize,
        CancellationToken ct = default);
    Task<MemberDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<HealthRecordDto?> GetHealthRecordAsync(int id, CancellationToken ct = default);
    Task<MemberEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<MemberDto?> GetForDeleteAsync(int id, CancellationToken ct = default);
    Task<Result> CreateAsync(MemberCreateViewModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(MemberEditViewModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
