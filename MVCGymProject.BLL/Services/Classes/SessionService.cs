using AutoMapper;
using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.Services.Interfaces;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

namespace MVCGymProject.BLL.Services.Classes;

public class SessionService : ISessionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private IGenericRepository<Session> Sessions => _unitOfWork.Repository<Session>();
    private IGenericRepository<Trainer> Trainers => _unitOfWork.Repository<Trainer>();
    private IGenericRepository<Category> Categories => _unitOfWork.Repository<Category>();
    private IGenericRepository<Booking> Bookings => _unitOfWork.Repository<Booking>();

    public async Task<PagedResult<SessionDto>> GetPagedAsync(string? search = null, int? categoryId = null,
        string? status = null, int page = 1, int pageSize = PagingDefaults.PageSize,
        CancellationToken ct = default)
    {
        var sessions = await Sessions.GetAllAsync(false, ct,
            s => s.Trainer, s => s.Category, s => s.Bookings);

        var dtos = _mapper.Map<List<SessionDto>>(sessions).AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            dtos = dtos.Where(s =>
                s.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.TrainerName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.CategoryName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (categoryId is > 0)
        {
            dtos = dtos.Where(s => s.CategoryId == categoryId.Value);
        }

        dtos = status switch
        {
            "upcoming" => dtos.Where(s => s.IsFuture),
            "ongoing" => dtos.Where(s => s.IsOngoing),
            "finished" => dtos.Where(s => s.IsFinished),
            _ => dtos
        };

        return PagedResult<SessionDto>.Create(dtos.OrderBy(s => s.StartDate), page, pageSize);
    }

    public async Task<SessionDetailsDto?> GetDetailsAsync(int id, CancellationToken ct = default)
    {
        var session = await Sessions.GetByIdAsync(id, false, ct,
            s => s.Trainer, s => s.Category, s => s.Bookings);
        if (session is null)
        {
            return null;
        }

        var dto = _mapper.Map<SessionDetailsDto>(session);

        var bookings = await Bookings.FindAsync(b => b.SessionId == id, false, ct, b => b.Member, b => b.Session);
        dto.Bookings = bookings
            .OrderBy(b => b.Member.Name)
            .Select(b => _mapper.Map<BookingDto>(b))
            .ToList();

        return dto;
    }

    public async Task<SessionFormLookupsDto> GetFormLookupsAsync(CancellationToken ct = default)
    {
        var trainers = await Trainers.GetAllAsync(ct: ct);
        var categories = await Categories.GetAllAsync(ct: ct);

        return new SessionFormLookupsDto
        {
            Trainers = _mapper.Map<List<TrainerDto>>(trainers).OrderBy(t => t.Name).ToList(),
            Categories = _mapper.Map<List<CategoryDto>>(categories).OrderBy(c => c.CategoryName).ToList()
        };
    }

    public async Task<SessionEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
    {
        var session = await Sessions.GetByIdAsync(id, false, ct);
        return session is null ? null : _mapper.Map<SessionEditViewModel>(session);
    }

    public async Task<SessionDto?> GetForDeleteAsync(int id, CancellationToken ct = default)
    {
        var session = await Sessions.GetByIdAsync(id, false, ct,
            s => s.Trainer, s => s.Category, s => s.Bookings);
        return session is null ? null : _mapper.Map<SessionDto>(session);
    }

    public async Task<Result> CreateAsync(SessionCreateViewModel model, CancellationToken ct = default)
    {
        var validation = await ValidateAsync(model.Capacity, model.StartDate, model.EndDate,
            model.TrainerId, model.CategoryId, ct);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        var session = _mapper.Map<Session>(model);
        session.CreatedAt = DateTime.UtcNow;

        await Sessions.AddAsync(session, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(SessionEditViewModel model, CancellationToken ct = default)
    {
        var session = await Sessions.GetByIdAsync(model.Id, true, ct);
        if (session is null)
        {
            return Result.Failure("Session not found.");
        }

        var validation = await ValidateAsync(model.Capacity, model.StartDate, model.EndDate,
            model.TrainerId, model.CategoryId, ct);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        var bookedCount = await Bookings.CountAsync(b => b.SessionId == model.Id, ct);
        if (model.Capacity < bookedCount)
        {
            return Result.Failure(
                $"Capacity cannot be lower than the {bookedCount} member(s) already booked on this session.");
        }

        _mapper.Map(model, session);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var session = await Sessions.GetByIdAsync(id, true, ct);
        if (session is null)
        {
            return Result.Failure("Session not found.");
        }

        if (session.StartDate > DateTime.UtcNow)
        {
            return Result.Failure("Future sessions cannot be deleted.");
        }

        var bookings = await Bookings.FindAsync(b => b.SessionId == id, true, ct);
        foreach (var booking in bookings)
        {
            Bookings.Remove(booking);
        }

        Sessions.Remove(session);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }

    private async Task<Result> ValidateAsync(int? capacity, DateTime? startDate, DateTime? endDate,
        int trainerId, int categoryId, CancellationToken ct)
    {
        if (capacity is null || capacity < ValidationRules.MinSessionCapacity || capacity > ValidationRules.MaxSessionCapacity)
        {
            return Result.Failure("Capacity must be between 1 and 25.");
        }

        if (startDate is null || endDate is null)
        {
            return Result.Failure("Start date and end date are required.");
        }

        if (endDate <= startDate)
        {
            return Result.Failure("End date must be after the start date.");
        }

        if (!await Trainers.AnyAsync(t => t.Id == trainerId, ct))
        {
            return Result.Failure("The selected trainer does not exist.");
        }

        if (!await Categories.AnyAsync(c => c.Id == categoryId, ct))
        {
            return Result.Failure("The selected category does not exist.");
        }

        return Result.Success();
    }
}
