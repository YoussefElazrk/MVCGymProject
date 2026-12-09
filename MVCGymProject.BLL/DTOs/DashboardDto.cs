namespace MVCGymProject.BLL.DTOs;

/// <summary>
/// The numbers the landing page and the dashboard show. Everything here is
/// derived from the database at request time, nothing is stored.
/// </summary>
public class DashboardDto
{
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int TotalTrainers { get; set; }
    public int TotalPlans { get; set; }
    public int ActivePlans { get; set; }
    public int TotalSessions { get; set; }
    public int UpcomingSessions { get; set; }
    public int OngoingSessions { get; set; }
    public int FinishedSessions { get; set; }
    public int TotalBookings { get; set; }
    public int ActiveMemberships { get; set; }
    public decimal ActiveMembershipValue { get; set; }

    public IReadOnlyList<MemberDto> RecentMembers { get; set; } = [];
    public IReadOnlyList<SessionDto> NextSessions { get; set; } = [];
    public IReadOnlyList<PlanUsageDto> PlanUsage { get; set; } = [];
}

public class PlanUsageDto
{
    public string PlanName { get; set; } = default!;
    public decimal Price { get; set; }
    public int ActiveMembers { get; set; }
}
