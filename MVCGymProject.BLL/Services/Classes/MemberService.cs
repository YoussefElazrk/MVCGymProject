using AutoMapper;
using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

using MVCGymProject.DAL.Models.Enums;

namespace MVCGymProject.BLL.Services.Classes;

public class MemberService : IMemberService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MemberService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private IGenericRepository<Member> Members => _unitOfWork.Repository<Member>();
    private IGenericRepository<Membership> Memberships => _unitOfWork.Repository<Membership>();
    private IGenericRepository<Booking> Bookings => _unitOfWork.Repository<Booking>();

    public async Task<PagedResult<MemberDto>> GetPagedAsync(string? search = null, Gender? gender = null,
        bool? hasActiveMembership = null, int page = 1, int pageSize = PagingDefaults.PageSize,
        CancellationToken ct = default)
    {
        var members = await Members.GetAllAsync(ct: ct);
        var activeMemberships = await Memberships.FindAsync(ms => ms.EndDate > DateTime.UtcNow, false, ct, ms => ms.Plan);

        var plansByMember = activeMemberships
            .GroupBy(ms => ms.MemberId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(ms => ms.EndDate).First().Plan.Name);

        var dtos = _mapper.Map<List<MemberDto>>(members);

        foreach (var dto in dtos)
        {
            if (plansByMember.TryGetValue(dto.Id, out var planName))
            {
                dto.HasActiveMembership = true;
                dto.CurrentPlanName = planName;
            }
        }

        var query = dtos.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(m =>
                m.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                m.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                m.PhoneNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                m.Address.City.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (gender.HasValue)
        {
            query = query.Where(m => m.Gender == gender.Value);
        }

        if (hasActiveMembership.HasValue)
        {
            query = query.Where(m => m.HasActiveMembership == hasActiveMembership.Value);
        }

        return PagedResult<MemberDto>.Create(query.OrderBy(m => m.Name), page, pageSize);
    }

    public async Task<MemberDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var member = await Members.GetByIdAsync(id, false, ct, m => m.HealthRecord);
        if (member is null)
        {
            return null;
        }

        var dto = _mapper.Map<MemberDetailsDto>(member);

        var memberships = await Memberships.FindAsync(ms => ms.MemberId == id, false, ct, ms => ms.Plan);
        dto.Memberships = memberships
            .OrderByDescending(ms => ms.EndDate)
            .Select(ms => _mapper.Map<MembershipDto>(ms))
            .ToList();

        dto.ActiveMembership = dto.Memberships.FirstOrDefault(ms => ms.IsActive);
        dto.HasActiveMembership = dto.ActiveMembership is not null;
        dto.CurrentPlanName = dto.ActiveMembership?.PlanName;

        var bookings = await Bookings.FindAsync(b => b.MemberId == id, false, ct, b => b.Session);
        dto.Bookings = bookings
            .OrderByDescending(b => b.Session.StartDate)
            .Select(b => _mapper.Map<BookingDto>(b))
            .ToList();

        return dto;
    }

    public async Task<HealthRecordDto?> GetHealthRecordAsync(int id, CancellationToken ct = default)
    {
        var member = await Members.GetByIdAsync(id, false, ct, m => m.HealthRecord);
        if (member?.HealthRecord is null)
        {
            return null;
        }

        return _mapper.Map<HealthRecordDto>(member.HealthRecord);
    }

    public async Task<MemberEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
    {
        var member = await Members.GetByIdAsync(id, false, ct);
        return member is null ? null : _mapper.Map<MemberEditViewModel>(member);
    }

    public async Task<MemberDto?> GetForDeleteAsync(int id, CancellationToken ct = default)
    {
        var member = await Members.GetByIdAsync(id, false, ct);
        if (member is null)
        {
            return null;
        }

        var dto = _mapper.Map<MemberDto>(member);
        dto.HasActiveMembership = await HasActiveMembershipAsync(id, ct);
        return dto;
    }

    public async Task<Result> CreateAsync(MemberCreateViewModel model, CancellationToken ct = default)
    {
        var email = model.Email.Trim();
        var phone = model.PhoneNumber.Trim();

        if (!ValidationRules.IsValidEmail(email))
        {
            return Result.Failure("Enter a valid email address.");
        }

        if (!ValidationRules.IsValidEgyptianPhone(phone))
        {
            return Result.Failure("Phone must be a valid Egyptian mobile number: 010, 011, 012 or 015 followed by 8 digits.");
        }

        if (await EmailExistsAsync(email, null, ct))
        {
            return Result.Failure("Another member is already registered with this email address.");
        }

        if (await PhoneExistsAsync(phone, null, ct))
        {
            return Result.Failure("Another member is already registered with this phone number.");
        }

        var member = _mapper.Map<Member>(model);
        member.Email = email;
        member.PhoneNumber = phone;
        member.CreatedAt = DateTime.UtcNow;   // Join date is set automatically.

        await Members.AddAsync(member, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(MemberEditViewModel model, CancellationToken ct = default)
    {
        var member = await Members.GetByIdAsync(model.Id, true, ct);
        if (member is null)
        {
            return Result.Failure("Member not found.");
        }

        var email = model.Email.Trim();
        var phone = model.PhoneNumber.Trim();

        if (!ValidationRules.IsValidEmail(email))
        {
            return Result.Failure("Enter a valid email address.");
        }

        if (!ValidationRules.IsValidEgyptianPhone(phone))
        {
            return Result.Failure("Phone must be a valid Egyptian mobile number: 010, 011, 012 or 015 followed by 8 digits.");
        }

        if (await EmailExistsAsync(email, model.Id, ct))
        {
            return Result.Failure("Another member is already registered with this email address.");
        }

        if (await PhoneExistsAsync(phone, model.Id, ct))
        {
            return Result.Failure("Another member is already registered with this phone number.");
        }

        _mapper.Map(model, member);
        member.Email = email;
        member.PhoneNumber = phone;

        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var member = await Members.GetByIdAsync(id, true, ct);
        if (member is null)
        {
            return Result.Failure("Member not found.");
        }

        var bookings = (await Bookings.FindAsync(b => b.MemberId == id, true, ct, b => b.Session)).ToList();

        var activeBookings = bookings.Where(b => b.Session.EndDate > DateTime.UtcNow).ToList();
        if (activeBookings.Count > 0)
        {
            return Result.Failure(
                $"Cannot delete this member: they still have {activeBookings.Count} active booking(s). Cancel the bookings first.");
        }

        // The database refuses to delete rows that are still referenced, so the
        // finished history is removed together with the member.
        foreach (var booking in bookings)
        {
            Bookings.Remove(booking);
        }

        var memberships = await Memberships.FindAsync(ms => ms.MemberId == id, true, ct);
        foreach (var membership in memberships)
        {
            Memberships.Remove(membership);
        }

        Members.Remove(member);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    private Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken ct) =>
        Members.AnyAsync(m => m.Email == email && (excludeId == null || m.Id != excludeId), ct);

    private Task<bool> PhoneExistsAsync(string phone, int? excludeId, CancellationToken ct) =>
        Members.AnyAsync(m => m.PhoneNumber == phone && (excludeId == null || m.Id != excludeId), ct);

    private Task<bool> HasActiveMembershipAsync(int memberId, CancellationToken ct) =>
        Memberships.AnyAsync(ms => ms.MemberId == memberId && ms.EndDate > DateTime.UtcNow, ct);
}
