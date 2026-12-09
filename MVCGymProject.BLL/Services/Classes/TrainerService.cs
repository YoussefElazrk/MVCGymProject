using AutoMapper;
using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

using MVCGymProject.DAL.Models.Enums;

namespace MVCGymProject.BLL.Services.Classes;

public class TrainerService : ITrainerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TrainerService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private IGenericRepository<Trainer> Trainers => _unitOfWork.Repository<Trainer>();
    private IGenericRepository<Session> Sessions => _unitOfWork.Repository<Session>();
    private IGenericRepository<Booking> Bookings => _unitOfWork.Repository<Booking>();

    public async Task<PagedResult<TrainerDto>> GetPagedAsync(string? search = null, Specialty? specialty = null,
        int page = 1, int pageSize = PagingDefaults.PageSize, CancellationToken ct = default)
    {
        var trainers = await Trainers.GetAllAsync(false, ct, t => t.Sessions);
        var dtos = _mapper.Map<List<TrainerDto>>(trainers).AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            dtos = dtos.Where(t =>
                t.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.PhoneNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.Address.City.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (specialty.HasValue)
        {
            dtos = dtos.Where(t => t.Specialty == specialty.Value);
        }

        return PagedResult<TrainerDto>.Create(dtos.OrderBy(t => t.Name), page, pageSize);
    }

    public async Task<TrainerDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var trainer = await Trainers.GetByIdAsync(id, false, ct, t => t.Sessions);
        if (trainer is null)
        {
            return null;
        }

        var dto = _mapper.Map<TrainerDetailsDto>(trainer);

        var sessions = await Sessions.FindAsync(s => s.TrainerId == id, false, ct,
            s => s.Trainer, s => s.Category, s => s.Bookings);

        var sessionDtos = sessions
            .OrderBy(s => s.StartDate)
            .Select(s => _mapper.Map<SessionDto>(s))
            .ToList();

        dto.UpcomingSessions = sessionDtos.Where(s => s.StartDate > DateTime.UtcNow).ToList();
        dto.FinishedSessionsCount = sessionDtos.Count(s => s.IsFinished);
        dto.SessionsCount = sessionDtos.Count;

        return dto;
    }

    public async Task<TrainerEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
    {
        var trainer = await Trainers.GetByIdAsync(id, false, ct);
        return trainer is null ? null : _mapper.Map<TrainerEditViewModel>(trainer);
    }

    public async Task<TrainerDto?> GetForDeleteAsync(int id, CancellationToken ct = default)
    {
        var trainer = await Trainers.GetByIdAsync(id, false, ct, t => t.Sessions);
        return trainer is null ? null : _mapper.Map<TrainerDto>(trainer);
    }

    public async Task<Result> CreateAsync(TrainerCreateViewModel model, CancellationToken ct = default)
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
            return Result.Failure("Another trainer is already registered with this email address.");
        }

        if (await PhoneExistsAsync(phone, null, ct))
        {
            return Result.Failure("Another trainer is already registered with this phone number.");
        }

        var trainer = _mapper.Map<Trainer>(model);
        trainer.Email = email;
        trainer.PhoneNumber = phone;
        trainer.CreatedAt = DateTime.UtcNow;   // Hire date is set automatically.

        await Trainers.AddAsync(trainer, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(TrainerEditViewModel model, CancellationToken ct = default)
    {
        var trainer = await Trainers.GetByIdAsync(model.Id, true, ct);
        if (trainer is null)
        {
            return Result.Failure("Trainer not found.");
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
            return Result.Failure("Another trainer is already registered with this email address.");
        }

        if (await PhoneExistsAsync(phone, model.Id, ct))
        {
            return Result.Failure("Another trainer is already registered with this phone number.");
        }

        _mapper.Map(model, trainer);
        trainer.Email = email;
        trainer.PhoneNumber = phone;

        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var trainer = await Trainers.GetByIdAsync(id, true, ct);
        if (trainer is null)
        {
            return Result.Failure("Trainer not found.");
        }

        var sessions = (await Sessions.FindAsync(s => s.TrainerId == id, true, ct)).ToList();

        var futureSessions = sessions.Where(s => s.StartDate > DateTime.UtcNow).ToList();
        if (futureSessions.Count > 0)
        {
            return Result.Failure(
                $"Cannot delete this trainer: they still have {futureSessions.Count} upcoming session(s). Delete or reassign those sessions first.");
        }

        // Finished sessions stay referenced by their bookings, so they are removed
        // together with the trainer.
        foreach (var session in sessions)
        {
            var bookings = await Bookings.FindAsync(b => b.SessionId == session.Id, true, ct);
            foreach (var booking in bookings)
            {
                Bookings.Remove(booking);
            }

            Sessions.Remove(session);
        }

        Trainers.Remove(trainer);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    private Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken ct) =>
        Trainers.AnyAsync(t => t.Email == email && (excludeId == null || t.Id != excludeId), ct);

    private Task<bool> PhoneExistsAsync(string phone, int? excludeId, CancellationToken ct) =>
        Trainers.AnyAsync(t => t.PhoneNumber == phone && (excludeId == null || t.Id != excludeId), ct);
}
