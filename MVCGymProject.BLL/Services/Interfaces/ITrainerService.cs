using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;

using MVCGymProject.DAL.Models.Enums;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface ITrainerService
{
    Task<PagedResult<TrainerDto>> GetPagedAsync(string? search = null, Specialty? specialty = null,
        int page = 1, int pageSize = PagingDefaults.PageSize, CancellationToken ct = default);
    Task<TrainerDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<TrainerEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<TrainerDto?> GetForDeleteAsync(int id, CancellationToken ct = default);
    Task<Result> CreateAsync(TrainerCreateViewModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(TrainerEditViewModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
