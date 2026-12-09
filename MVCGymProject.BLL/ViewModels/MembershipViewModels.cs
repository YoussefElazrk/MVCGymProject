using System.ComponentModel.DataAnnotations;
using MVCGymProject.BLL.Common;
using MVCGymProject.BLL.DTOs;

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

/// <summary>What the memberships page needs: the filters, and the page of memberships.</summary>
public class MembershipListViewModel
{
    public string? Search { get; set; }
    public string? Status { get; set; }
    public PagedResult<MembershipDto> Memberships { get; set; } = new();

    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(Status);
}
