namespace MVCGymProject.BLL.DTOs;

public class BookingIndexDto
{
    public string? Search { get; set; }
    public IEnumerable<SessionDto> OngoingSessions { get; set; } = [];
    public IEnumerable<SessionDto> UpcomingSessions { get; set; } = [];
}

public class BookingFormLookupsDto
{
    public IEnumerable<SessionDto> Sessions { get; set; } = [];
    public IEnumerable<MemberDto> Members { get; set; } = [];
}

public class SessionBookingsDto
{
    public SessionDto Session { get; set; } = default!;
    public IEnumerable<BookingDto> Bookings { get; set; } = [];
}
