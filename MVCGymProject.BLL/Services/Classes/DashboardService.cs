using AutoMapper;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

namespace MVCGymProject.BLL.Services.Classes;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DashboardService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private IGenericRepository<Member> Members => _unitOfWork.Repository<Member>();
    private IGenericRepository<Trainer> Trainers => _unitOfWork.Repository<Trainer>();
    private IGenericRepository<Session> Sessions => _unitOfWork.Repository<Session>();
    private IGenericRepository<Plan> Plans => _unitOfWork.Repository<Plan>();
    private IGenericRepository<Membership> Memberships => _unitOfWork.Repository<Membership>();
    private IGenericRepository<Booking> Bookings => _unitOfWork.Repository<Booking>();

    public async Task<DashboardDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var members = (await Members.GetAllAsync(ct: ct)).ToList();
        var plans = (await Plans.GetAllAsync(false, ct, p => p.Memberships)).ToList();
        var sessions = (await Sessions.GetAllAsync(false, ct,
            s => s.Trainer, s => s.Category, s => s.Bookings)).ToList();
        var activeMemberships = (await Memberships.FindAsync(ms => ms.EndDate > now, false, ct, ms => ms.Plan)).ToList();

        var sessionDtos = _mapper.Map<List<SessionDto>>(sessions);

        var summary = new DashboardDto
        {
            TotalMembers = members.Count,
            ActiveMembers = activeMemberships.Select(ms => ms.MemberId).Distinct().Count(),
            TotalTrainers = await Trainers.CountAsync(_ => true, ct),
            TotalPlans = plans.Count,
            ActivePlans = plans.Count(p => p.IsActive),
            TotalSessions = sessions.Count,
            UpcomingSessions = sessions.Count(s => s.StartDate > now),
            OngoingSessions = sessions.Count(s => s.StartDate <= now && s.EndDate >= now),
            FinishedSessions = sessions.Count(s => s.EndDate < now),
            TotalBookings = await Bookings.CountAsync(_ => true, ct),
            ActiveMemberships = activeMemberships.Count,
            ActiveMembershipValue = activeMemberships.Sum(ms => ms.Plan.Price),

            RecentMembers = members
                .OrderByDescending(m => m.CreatedAt)
                .Take(5)
                .Select(m => _mapper.Map<MemberDto>(m))
                .ToList(),

            NextSessions = sessionDtos
                .Where(s => s.EndDate >= now)
                .OrderBy(s => s.StartDate)
                .Take(5)
                .ToList(),

            PlanUsage = plans
                .Select(p => new PlanUsageDto
                {
                    PlanName = p.Name,
                    Price = p.Price,
                    ActiveMembers = p.Memberships.Count(ms => ms.EndDate > now)
                })
                .OrderByDescending(p => p.ActiveMembers)
                .ToList()
        };

        return summary;
    }
}
