namespace MVCGymProject.PL.Data;

/// <summary>
/// The two roles the site knows about and the name of the policy that guards
/// the management pages. Kept in one place so the seeding, the policy and the
/// controllers cannot drift apart.
/// </summary>
public static class AppRoles
{
    /// <summary>Runs the gym: members, trainers, sessions, plans and the dashboard.</summary>
    public const string Admin = "Admin";

    /// <summary>Signs in to see their own account and change their password.</summary>
    public const string Member = "Member";

    /// <summary>Policy name: the user is signed in and holds the Admin role.</summary>
    public const string AdminOnly = "AdminOnly";

    /// <summary>Every role an account can be given, for the account screens.</summary>
    public static readonly string[] All = { Admin, Member };
}
