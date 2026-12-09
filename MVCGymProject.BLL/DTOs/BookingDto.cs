namespace MVCGymProject.BLL.DTOs;

public class BookingDto
{
    public int MemberId { get; set; }
    public int SessionId { get; set; }
    public string MemberName { get; set; } = default!;
    public string SessionDescription { get; set; } = default!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime BookingDate { get; set; }
    public bool IsAttended { get; set; }

    public bool IsFuture => StartDate > DateTime.UtcNow;
    public bool IsOngoing => StartDate <= DateTime.UtcNow && EndDate >= DateTime.UtcNow;
    public bool CanCancel => IsFuture;            // rule 5
    public bool CanMarkAttendance => IsOngoing;   // rule 6
}
