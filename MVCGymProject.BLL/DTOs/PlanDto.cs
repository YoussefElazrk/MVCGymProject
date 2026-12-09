namespace MVCGymProject.BLL.DTOs;

public class PlanDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public int TotalMembershipsCount { get; set; }
    public int ActiveMembershipsCount { get; set; }
}

public class PlanDetailsDto : PlanDto
{
    public IReadOnlyList<MembershipDto> Memberships { get; set; } = [];
}
