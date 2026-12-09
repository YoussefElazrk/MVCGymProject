using Microsoft.AspNetCore.Identity;

namespace MVCGymProject.DAL.Models.Identity;

/// <summary>
/// The account someone signs in with. The gym data (members, trainers) is
/// separate from this: a member is a gym record, a user is a login.
/// </summary>
public class ApplicationUser : IdentityUser<int>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;

    public string FullName => $"{FirstName} {LastName}".Trim();
}
