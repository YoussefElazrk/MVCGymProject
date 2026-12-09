using MVCGymProject.DAL.Models.Enums;

namespace MVCGymProject.BLL.DTOs;

public class TrainerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public AddressDto Address { get; set; } = new();
    public Specialty Specialty { get; set; }
    public DateTime HireDate { get; set; }
    public int SessionsCount { get; set; }
}

public class TrainerDetailsDto : TrainerDto
{
    public IReadOnlyList<SessionDto> UpcomingSessions { get; set; } = [];
    public int FinishedSessionsCount { get; set; }
}
