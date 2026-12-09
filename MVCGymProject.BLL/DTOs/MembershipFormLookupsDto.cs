namespace MVCGymProject.BLL.DTOs;

public class MembershipFormLookupsDto
{
    public IEnumerable<MemberDto> Members { get; set; } = [];
    public IEnumerable<PlanDto> Plans { get; set; } = [];
}
