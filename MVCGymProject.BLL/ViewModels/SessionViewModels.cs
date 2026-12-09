using MVCGymProject.BLL.Common;
using System.ComponentModel.DataAnnotations;
using MVCGymProject.BLL.DTOs;

namespace MVCGymProject.BLL.ViewModels;

public class SessionCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Description is required.")]
    [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Capacity is required.")]
    [Range(ValidationRules.MinSessionCapacity, ValidationRules.MaxSessionCapacity,
        ErrorMessage = "Capacity must be between 1 and 25.")]
    public int? Capacity { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Start date")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "End date")]
    public DateTime? EndDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a trainer.")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate.Value <= StartDate.Value)
        {
            yield return new ValidationResult("End date must be after the start date.", [nameof(EndDate)]);
        }
    }
}

public class SessionEditViewModel : SessionCreateViewModel
{
    public int Id { get; set; }
}

/// <summary>What the sessions page needs: the filters, the categories to filter by, and the page of sessions.</summary>
public class SessionListViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Status { get; set; }
    public IReadOnlyList<CategoryDto> Categories { get; set; } = [];
    public PagedResult<SessionDto> Sessions { get; set; } = new();

    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || CategoryId.HasValue || !string.IsNullOrWhiteSpace(Status);
}
