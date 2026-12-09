using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberDto>> GetAllAsync(CancellationToken ct = default);
    Task<MemberDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<HealthRecordDto?> GetHealthRecordAsync(int id, CancellationToken ct = default);
    Task<MemberEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<MemberDto?> GetForDeleteAsync(int id, CancellationToken ct = default);
    Task<Result> CreateAsync(MemberCreateViewModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(MemberEditViewModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
