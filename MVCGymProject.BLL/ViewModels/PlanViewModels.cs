using MVCGymProject.BLL.Common;
using System.ComponentModel.DataAnnotations;
using MVCGymProject.BLL.DTOs;

namespace MVCGymProject.BLL.ViewModels;

public class PlanEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Plan name is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Plan name must be between 3 and 50 characters.")]
    [Display(Name = "Plan name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Duration is required.")]
    [Range(ValidationRules.MinPlanDurationDays, ValidationRules.MaxPlanDurationDays,
        ErrorMessage = "Duration must be between 1 and 365 days.")]
    [Display(Name = "Duration (days)")]
    public int? DurationDays { get; set; }

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 9999999.99, ErrorMessage = "Price must be greater than zero.")]
    [Display(Name = "Price (EGP)")]
    public decimal? Price { get; set; }
}

/// <summary>What the plans page needs: the filters, and the page of plans.</summary>
public class PlanListViewModel
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
    public PagedResult<PlanDto> Plans { get; set; } = new();

    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || IsActive.HasValue;
}
