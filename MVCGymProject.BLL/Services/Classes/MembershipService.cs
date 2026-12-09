using AutoMapper;
using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

namespace MVCGymProject.BLL.Services.Classes;

public class MembershipService : IMembershipService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MembershipService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private IGenericRepository<Membership> Memberships => _unitOfWork.Repository<Membership>();
    private IGenericRepository<Member> Members => _unitOfWork.Repository<Member>();
    private IGenericRepository<Plan> Plans => _unitOfWork.Repository<Plan>();

    public async Task<PagedResult<MembershipDto>> GetPagedAsync(string? search = null, string? status = null,
        int page = 1, int pageSize = PagingDefaults.PageSize, CancellationToken ct = default)
    {
        var memberships = await Memberships.GetAllAsync(false, ct, ms => ms.Member, ms => ms.Plan);
        var dtos = _mapper.Map<List<MembershipDto>>(memberships).AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            dtos = dtos.Where(ms =>
                ms.MemberName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                ms.PlanName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        dtos = status switch
        {
            "active" => dtos.Where(ms => ms.IsActive),
            "expired" => dtos.Where(ms => !ms.IsActive),
            _ => dtos
        };

        return PagedResult<MembershipDto>.Create(
            dtos.OrderByDescending(ms => ms.IsActive).ThenByDescending(ms => ms.EndDate), page, pageSize);
    }

    public async Task<MembershipDto?> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var membership = await Memberships.GetByIdAsync(id, false, ct, ms => ms.Member, ms => ms.Plan);
        return membership is null ? null : _mapper.Map<MembershipDto>(membership);
    }

    public async Task<MembershipFormLookupsDto> GetFormLookupsAsync(CancellationToken ct = default)
    {
        var members = await Members.GetAllAsync(ct: ct);
        var plans = await Plans.FindAsync(p => p.IsActive, false, ct);

        return new MembershipFormLookupsDto
        {
            Members = _mapper.Map<List<MemberDto>>(members).OrderBy(m => m.Name).ToList(),
            Plans = _mapper.Map<List<PlanDto>>(plans).OrderBy(p => p.Price).ToList()
        };
    }

    public async Task<Result> CreateAsync(MembershipCreateViewModel model, CancellationToken ct = default)
    {
        var member = await Members.GetByIdAsync(model.MemberId, false, ct);
        if (member is null)
        {
            return Result.Failure("The selected member does not exist.");
        }

        var plan = await Plans.GetByIdAsync(model.PlanId, false, ct);
        if (plan is null)
        {
            return Result.Failure("The selected plan does not exist.");
        }

        if (!plan.IsActive)
        {
            return Result.Failure($"The plan \"{plan.Name}\" is deactivated and cannot be assigned.");
        }

        var hasActiveMembership = await Memberships.AnyAsync(
            ms => ms.MemberId == model.MemberId && ms.EndDate > DateTime.UtcNow, ct);
        if (hasActiveMembership)
        {
            return Result.Failure($"{member.Name} already has an active membership. Cancel it before assigning a new one.");
        }

        var startDate = DateTime.UtcNow;
        var membership = new Membership
        {
            MemberId = model.MemberId,
            PlanId = model.PlanId,
            CreatedAt = startDate,
            EndDate = startDate.AddDays(plan.DurationDays)   // End date is calculated from the plan duration.
        };

        await Memberships.AddAsync(membership, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        var membership = await Memberships.GetByIdAsync(id, true, ct);
        if (membership is null)
        {
            return Result.Failure("Membership not found.");
        }

        if (membership.EndDate <= DateTime.UtcNow)
        {
            return Result.Failure("Only active memberships can be cancelled.");
        }

        // Cancelling a membership removes the member's memberships on that plan.
        var memberships = await Memberships.FindAsync(
            ms => ms.MemberId == membership.MemberId && ms.PlanId == membership.PlanId, true, ct);

        foreach (var item in memberships)
        {
            Memberships.Remove(item);
        }

        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
