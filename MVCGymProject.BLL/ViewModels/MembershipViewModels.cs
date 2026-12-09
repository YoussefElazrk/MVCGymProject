using System.ComponentModel.DataAnnotations;

namespace MVCGymProject.BLL.ViewModels;

public class MembershipCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a member.")]
    [Display(Name = "Member")]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a plan.")]
    [Display(Name = "Plan")]
    public int PlanId { get; set; }
}
