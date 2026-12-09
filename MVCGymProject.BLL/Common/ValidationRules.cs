using System.Text.RegularExpressions;

namespace MVCGymProject.BLL.Common;

/// <summary>
/// The shared limits and formats from the specification (sections 8 and 9).
/// Keeping them in one place means the view models, the services and the
/// database constraints all talk about the same numbers.
/// </summary>
public static class ValidationRules
{
    public const string EgyptianPhonePattern = @"^01[0125][0-9]{8}$";
    public const string BloodTypePattern = @"^(A|B|AB|O)[+-]$";
    public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    public const int MinSessionCapacity = 1;
    public const int MaxSessionCapacity = 25;
    public const int MinPlanDurationDays = 1;
    public const int MaxPlanDurationDays = 365;

    private static readonly Regex PhoneRegex = new(EgyptianPhonePattern, RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new(EmailPattern, RegexOptions.Compiled);

    public static bool IsValidEgyptianPhone(string? phone) =>
        !string.IsNullOrWhiteSpace(phone) && PhoneRegex.IsMatch(phone.Trim());

    public static bool IsValidEmail(string? email) =>
        !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email.Trim());
}
