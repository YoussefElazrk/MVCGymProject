using AutoMapper;
using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

namespace MVCGymProject.BLL.Services.Classes;

public class PlanService : IPlanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private IGenericRepository<Plan> Plans => _unitOfWork.Repository<Plan>();
    private IGenericRepository<Membership> Memberships => _unitOfWork.Repository<Membership>();

    public async Task<PagedResult<PlanDto>> GetPagedAsync(string? search = null, bool? isActive = null,
        int page = 1, int pageSize = PagingDefaults.PageSize, CancellationToken ct = default)
    {
        var plans = await Plans.GetAllAsync(false, ct, p => p.Memberships);
        var dtos = _mapper.Map<List<PlanDto>>(plans).AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            dtos = dtos.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (isActive.HasValue)
        {
            dtos = dtos.Where(p => p.IsActive == isActive.Value);
        }

        return PagedResult<PlanDto>.Create(dtos.OrderBy(p => p.Price), page, pageSize);
    }

    public async Task<PlanDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var plan = await Plans.GetByIdAsync(id, false, ct, p => p.Memberships);
        if (plan is null)
        {
            return null;
        }

        var dto = _mapper.Map<PlanDetailsDto>(plan);

        var memberships = await Memberships.FindAsync(ms => ms.PlanId == id, false, ct, ms => ms.Member, ms => ms.Plan);
        dto.Memberships = memberships
            .OrderByDescending(ms => ms.EndDate)
            .Select(ms => _mapper.Map<MembershipDto>(ms))
            .ToList();

        return dto;
    }

    public async Task<PlanEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
    {
        var plan = await Plans.GetByIdAsync(id, false, ct);
        return plan is null ? null : _mapper.Map<PlanEditViewModel>(plan);
    }

    public async Task<Result> UpdateAsync(PlanEditViewModel model, CancellationToken ct = default)
    {
        var plan = await Plans.GetByIdAsync(model.Id, true, ct);
        if (plan is null)
        {
            return Result.Failure("Plan not found.");
        }

        var activeMemberships = await Memberships.CountAsync(
            ms => ms.PlanId == model.Id && ms.EndDate > DateTime.UtcNow, ct);
        if (activeMemberships > 0)
        {
            return Result.Failure(
                $"This plan cannot be updated: {activeMemberships} member(s) are currently on it. Wait until their memberships expire.");
        }

        if (model.DurationDays is null ||
            model.DurationDays < ValidationRules.MinPlanDurationDays ||
            model.DurationDays > ValidationRules.MaxPlanDurationDays)
        {
            return Result.Failure("Duration must be between 1 and 365 days.");
        }

        if (model.Price is null || model.Price <= 0)
        {
            return Result.Failure("Price must be greater than zero.");
        }

        _mapper.Map(model, plan);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> ToggleActiveAsync(int id, CancellationToken ct = default)
    {
        var plan = await Plans.GetByIdAsync(id, true, ct);
        if (plan is null)
        {
            return Result.Failure("Plan not found.");
        }

        if (plan.IsActive)
        {
            var activeMemberships = await Memberships.CountAsync(
                ms => ms.PlanId == id && ms.EndDate > DateTime.UtcNow, ct);
            if (activeMemberships > 0)
            {
                return Result.Failure(
                    $"This plan cannot be deactivated: {activeMemberships} member(s) are currently on it.");
            }
        }

        plan.IsActive = !plan.IsActive;
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
