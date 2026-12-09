using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerDto>> GetAllAsync(CancellationToken ct = default);
    Task<TrainerDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<TrainerEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<TrainerDto?> GetForDeleteAsync(int id, CancellationToken ct = default);
    Task<Result> CreateAsync(TrainerCreateViewModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(TrainerEditViewModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
