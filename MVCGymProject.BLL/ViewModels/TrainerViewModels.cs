using MVCGymProject.BLL.Common;
using MVCGymProject.DAL.Models.Enums;
using System.ComponentModel.DataAnnotations;
using MVCGymProject.BLL.DTOs;

namespace MVCGymProject.BLL.ViewModels;

public class TrainerCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters.")]
    [Display(Name = "Full name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(ValidationRules.EgyptianPhonePattern,
        ErrorMessage = "Phone must be a valid Egyptian mobile number: 010, 011, 012 or 015 followed by 8 digits.")]
    [Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }

    [Display(Name = "Gender")]
    public Gender Gender { get; set; } = Gender.Male;

    [Range(1, 9999, ErrorMessage = "Building number is required.")]
    [Display(Name = "Building no.")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required.")]
    [StringLength(30, ErrorMessage = "Street cannot exceed 30 characters.")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(30, ErrorMessage = "City cannot exceed 30 characters.")]
    public string City { get; set; } = string.Empty;

    [EnumDataType(typeof(Specialty), ErrorMessage = "Choose a specialty.")]
    [Display(Name = "Specialty")]
    public Specialty Specialty { get; set; } = Specialty.GeneralFitness;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOfBirth.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (DateOfBirth.Value >= today)
            {
                yield return new ValidationResult("Date of birth must be in the past.", [nameof(DateOfBirth)]);
            }
        }
    }
}

public class TrainerEditViewModel : TrainerCreateViewModel
{
    public int Id { get; set; }
}

/// <summary>What the trainers page needs: the filters, and the page of trainers.</summary>
public class TrainerListViewModel
{
    public string? Search { get; set; }
    public Specialty? Specialty { get; set; }
    public PagedResult<TrainerDto> Trainers { get; set; } = new();

    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || Specialty.HasValue;
}
