using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;

namespace MVCGymProject.BLL.Services.Interfaces;

public interface IBookingService
{
    Task<BookingIndexDto> GetIndexAsync(string? search = null, CancellationToken ct = default);
    Task<BookingFormLookupsDto> GetFormLookupsAsync(CancellationToken ct = default);
    Task<Result> CreateAsync(BookingCreateViewModel model, CancellationToken ct = default);
    Task<SessionBookingsDto?> GetMembersForUpcomingSessionAsync(int sessionId, CancellationToken ct = default);
    Task<SessionBookingsDto?> GetMembersForOngoingSessionsAsync(int sessionId, CancellationToken ct = default);
    Task<Result> CancelAsync(int memberId, int sessionId, CancellationToken ct = default);
    Task<Result> MarkAttendanceAsync(int memberId, int sessionId, CancellationToken ct = default);
}
