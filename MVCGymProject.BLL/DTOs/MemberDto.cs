using MVCGymProject.DAL.Models.Enums;

namespace MVCGymProject.BLL.DTOs;

public class MemberDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public AddressDto Address { get; set; } = new();
    public DateTime JoinDate { get; set; }
    public string? PhotoUrl { get; set; }
    public string? CurrentPlanName { get; set; }
    public bool HasActiveMembership { get; set; }

    public int Age
    {
        get
        {
            if (DateOfBirth == default)
            {
                return 0;
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }
    }
}

public class MemberDetailsDto : MemberDto
{
    public HealthRecordDto? HealthRecord { get; set; }
    public MembershipDto? ActiveMembership { get; set; }
    public IReadOnlyList<MembershipDto> Memberships { get; set; } = [];
    public IReadOnlyList<BookingDto> Bookings { get; set; } = [];
}
