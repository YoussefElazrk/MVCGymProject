namespace MVCGymProject.BLL.DTOs;

public class SessionDto
{
    public int Id { get; set; }
    public string Description { get; set; } = default!;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = default!;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = default!;
    public int BookedCount { get; set; }

    public int AvailableSeats => Math.Max(0, Capacity - BookedCount);
    public bool IsFull => BookedCount >= Capacity;
    public bool IsFuture => StartDate > DateTime.UtcNow;
    public bool IsOngoing => StartDate <= DateTime.UtcNow && EndDate >= DateTime.UtcNow;
    public bool IsFinished => EndDate < DateTime.UtcNow;
    public string StatusLabel => IsFuture ? "Upcoming" : IsOngoing ? "Ongoing" : "Finished";
}

public class SessionDetailsDto : SessionDto
{
    public IReadOnlyList<BookingDto> Bookings { get; set; } = [];
}

public class SessionFormLookupsDto
{
    public IEnumerable<TrainerDto> Trainers { get; set; } = [];
    public IEnumerable<CategoryDto> Categories { get; set; } = [];
}
