using MVCGymProject.BLL.Common;
using MVCGymProject.DAL.Models.Enums;
using System.ComponentModel.DataAnnotations;
using MVCGymProject.BLL.DTOs;

namespace MVCGymProject.BLL.ViewModels;

public class MemberCreateViewModel : IValidatableObject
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

    [StringLength(200)]
    [Display(Name = "Photo URL")]
    public string? PhotoUrl { get; set; }

    [Required(ErrorMessage = "Height is required.")]
    [Range(50, 250, ErrorMessage = "Height must be between 50 and 250 cm.")]
    [Display(Name = "Height (cm)")]
    public decimal? Height { get; set; }

    [Required(ErrorMessage = "Weight is required.")]
    [Range(20, 300, ErrorMessage = "Weight must be between 20 and 300 kg.")]
    [Display(Name = "Weight (kg)")]
    public decimal? Weight { get; set; }

    [Required(ErrorMessage = "Blood type is required.")]
    [RegularExpression(ValidationRules.BloodTypePattern, ErrorMessage = "Blood type must be one of A+, A-, B+, B-, AB+, AB-, O+, O-.")]
    [Display(Name = "Blood type")]
    public string BloodType { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Health notes")]
    public string? Note { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateOfBirth.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (DateOfBirth.Value >= today)
            {
                yield return new ValidationResult("Date of birth must be in the past.", [nameof(DateOfBirth)]);
            }
            else if (DateOfBirth.Value < today.AddYears(-100))
            {
                yield return new ValidationResult("Date of birth is not realistic.", [nameof(DateOfBirth)]);
            }
        }
    }
}

public class MemberEditViewModel : IValidatableObject
{
    public int Id { get; set; }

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

    [StringLength(200)]
    [Display(Name = "Photo URL")]
    public string? PhotoUrl { get; set; }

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

/// <summary>What the members page needs: the filters, and the page of members.</summary>
public class MemberListViewModel
{
    public string? Search { get; set; }
    public Gender? Gender { get; set; }
    public bool? HasActiveMembership { get; set; }
    public PagedResult<MemberDto> Members { get; set; } = new();

    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || Gender.HasValue || HasActiveMembership.HasValue;
}
