namespace MVCGymProject.BLL.DTOs;

public class MembershipDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = default!;
    public int PlanId { get; set; }
    public string PlanName { get; set; } = default!;
    public decimal PlanPrice { get; set; }
    public int PlanDurationDays { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // Rule 6: status is computed, never stored.
    public bool IsActive => EndDate > DateTime.UtcNow;
    public string Status => IsActive ? "Active" : "Expired";
}
