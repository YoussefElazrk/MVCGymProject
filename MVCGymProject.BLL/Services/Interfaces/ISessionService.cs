using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface ISessionService
{
    Task<IEnumerable<SessionDto>> GetAllAsync(CancellationToken ct = default);
    Task<SessionDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<SessionFormLookupsDto> GetFormLookupsAsync(CancellationToken ct = default);
    Task<SessionEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<SessionDto?> GetForDeleteAsync(int id, CancellationToken ct = default);
    Task<Result> CreateAsync(SessionCreateViewModel model, CancellationToken ct = default);
    Task<Result> UpdateAsync(SessionEditViewModel model, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
