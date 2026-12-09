using AutoMapper;
using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

namespace MVCGymProject.BLL.Services.Classes;

public class BookingService : IBookingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private IGenericRepository<Booking> Bookings => _unitOfWork.Repository<Booking>();
    private IGenericRepository<Session> Sessions => _unitOfWork.Repository<Session>();
    private IGenericRepository<Member> Members => _unitOfWork.Repository<Member>();
    private IGenericRepository<Membership> Memberships => _unitOfWork.Repository<Membership>();

    public async Task<BookingIndexDto> GetIndexAsync(string? search = null, CancellationToken ct = default)
    {
        var sessions = await Sessions.GetAllAsync(false, ct, s => s.Trainer, s => s.Category, s => s.Bookings);
        var dtos = _mapper.Map<List<SessionDto>>(sessions);
        var now = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            dtos = dtos
                .Where(s => s.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                            s.TrainerName.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return new BookingIndexDto
        {
            Search = search,
            OngoingSessions = dtos
                .Where(s => s.StartDate <= now && s.EndDate >= now)
                .OrderBy(s => s.EndDate)
                .ToList(),
            UpcomingSessions = dtos
                .Where(s => s.StartDate > now)
                .OrderBy(s => s.StartDate)
                .ToList()
        };
    }

    public async Task<BookingFormLookupsDto> GetFormLookupsAsync(CancellationToken ct = default)
    {
        var sessions = await Sessions.FindAsync(s => s.StartDate > DateTime.UtcNow, false, ct,
            s => s.Trainer, s => s.Category, s => s.Bookings);

        var openSessions = _mapper.Map<List<SessionDto>>(sessions)
            .Where(s => !s.IsFull)
            .OrderBy(s => s.StartDate)
            .ToList();

        // Only members with an active membership can book, so only they are offered.
        var activeMemberships = await Memberships.FindAsync(
            ms => ms.EndDate > DateTime.UtcNow, false, ct, ms => ms.Member);

        var members = activeMemberships
            .Select(ms => ms.Member)
            .GroupBy(m => m.Id)
            .Select(g => g.First())
            .OrderBy(m => m.Name)
            .Select(m => _mapper.Map<MemberDto>(m))
            .ToList();

        return new BookingFormLookupsDto
        {
            Sessions = openSessions,
            Members = members
        };
    }

    public async Task<Result> CreateAsync(BookingCreateViewModel model, CancellationToken ct = default)
    {
        var member = await Members.GetByIdAsync(model.MemberId, false, ct);
        if (member is null)
        {
            return Result.Failure("The selected member does not exist.");
        }

        var session = await Sessions.GetByIdAsync(model.SessionId, false, ct);
        if (session is null)
        {
            return Result.Failure("The selected session does not exist.");
        }

        var hasActiveMembership = await Memberships.AnyAsync(
            ms => ms.MemberId == model.MemberId && ms.EndDate > DateTime.UtcNow, ct);
        if (!hasActiveMembership)
        {
            return Result.Failure($"{member.Name} needs an active membership before booking a session.");
        }

        if (session.StartDate <= DateTime.UtcNow)
        {
            return Result.Failure("Only future sessions can be booked.");
        }

        var bookedCount = await Bookings.CountAsync(b => b.SessionId == model.SessionId, ct);
        if (bookedCount >= session.Capacity)
        {
            return Result.Failure($"This session is full: {bookedCount} of {session.Capacity} seats are taken.");
        }

        var alreadyBooked = await Bookings.AnyAsync(
            b => b.MemberId == model.MemberId && b.SessionId == model.SessionId, ct);
        if (alreadyBooked)
        {
            return Result.Failure($"{member.Name} is already booked on this session.");
        }

        var booking = new Booking
        {
            MemberId = model.MemberId,
            SessionId = model.SessionId,
            IsAttended = false,                 // rule 7: always starts as not attended
            CreatedAt = DateTime.UtcNow        // rule 8 of the booking table: booking date is set automatically
        };

        await Bookings.AddAsync(booking, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public Task<SessionBookingsDto?> GetMembersForUpcomingSessionAsync(int sessionId, CancellationToken ct = default) =>
        GetSessionBookingsAsync(sessionId, ct);

    public Task<SessionBookingsDto?> GetMembersForOngoingSessionsAsync(int sessionId, CancellationToken ct = default) =>
        GetSessionBookingsAsync(sessionId, ct);

    public async Task<Result> CancelAsync(int memberId, int sessionId, CancellationToken ct = default)
    {
        var booking = await Bookings.FirstOrDefaultAsync(
            b => b.MemberId == memberId && b.SessionId == sessionId, true, ct, b => b.Session);

        if (booking is null)
        {
            return Result.Failure("Booking not found.");
        }

        if (booking.Session.StartDate <= DateTime.UtcNow)
        {
            return Result.Failure("Only bookings for future sessions can be cancelled.");
        }

        Bookings.Remove(booking);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> MarkAttendanceAsync(int memberId, int sessionId, CancellationToken ct = default)
    {
        var booking = await Bookings.FirstOrDefaultAsync(
            b => b.MemberId == memberId && b.SessionId == sessionId, true, ct, b => b.Session);

        if (booking is null)
        {
            return Result.Failure("Booking not found.");
        }

        var now = DateTime.UtcNow;
        if (booking.Session.StartDate > now || booking.Session.EndDate < now)
        {
            return Result.Failure("Attendance can only be marked while the session is ongoing.");
        }

        booking.IsAttended = true;
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    private async Task<SessionBookingsDto?> GetSessionBookingsAsync(int sessionId, CancellationToken ct)
    {
        var session = await Sessions.GetByIdAsync(sessionId, false, ct,
            s => s.Trainer, s => s.Category, s => s.Bookings);

        if (session is null)
        {
            return null;
        }

        var bookings = await Bookings.FindAsync(b => b.SessionId == sessionId, false, ct, b => b.Member, b => b.Session);

        return new SessionBookingsDto
        {
            Session = _mapper.Map<SessionDto>(session),
            Bookings = bookings
                .OrderBy(b => b.Member.Name)
                .Select(b => _mapper.Map<BookingDto>(b))
                .ToList()
        };
    }
}
