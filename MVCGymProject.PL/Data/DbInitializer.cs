using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCGymProject.DAL.Data;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Models.Identity;

namespace MVCGymProject.PL.Data;

/// <summary>
/// Applies the migrations, creates the roles, seeds the starting plans and makes
/// sure there is at least one administrator the first time the site runs.
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<GymDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbInitializer));

        await context.Database.MigrateAsync();

        foreach (var roleName in new[] { AppRoles.Admin, AppRoles.Member })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<int>(roleName));
            }
        }

        // The document gives the plans page no create action (update, deactivate and
        // view only), so a fresh database needs a starting set to be usable.
        if (!await context.Plans.AnyAsync())
        {
            var now = DateTime.UtcNow;
            context.Plans.AddRange(
                new Plan
                {
                    Name = "Basic",
                    Description = "Gym floor access during staffed hours.",
                    DurationDays = 30,
                    Price = 500m,
                    IsActive = true,
                    CreatedAt = now
                },
                new Plan
                {
                    Name = "Premium",
                    Description = "Gym floor, all classes and one trainer session a week.",
                    DurationDays = 90,
                    Price = 1500m,
                    IsActive = true,
                    CreatedAt = now
                },
                new Plan
                {
                    Name = "Annual",
                    Description = "A full year of access at the best rate.",
                    DurationDays = 365,
                    Price = 4000m,
                    IsActive = true,
                    CreatedAt = now
                });

            await context.SaveChangesAsync();
            logger.LogInformation("Seeded the three starting plans.");
        }

        // One administrator and one member, created only when they are missing, so
        // the site works on a fresh clone without editing any file by hand. An
        // existing account keeps its password: changing SeedAdmin:Password later
        // does not overwrite it.
        await EnsureAccountAsync(userManager, logger, AppRoles.Admin,
            configuration["SeedAdmin:Email"] ?? "admin@gym.local",
            configuration["SeedAdmin:Password"],
            "Gym", "Admin");

        await EnsureAccountAsync(userManager, logger, AppRoles.Member,
            configuration["SeedMember:Email"] ?? "member@gym.local",
            configuration["SeedMember:Password"],
            "Demo", "Member");
    }

    private static async Task EnsureAccountAsync(
        UserManager<ApplicationUser> userManager,
        ILogger logger,
        string role,
        string email,
        string? configuredPassword,
        string firstName,
        string lastName)
    {
        var account = await userManager.FindByEmailAsync(email);

        if (account is null)
        {
            var generated = string.IsNullOrWhiteSpace(configuredPassword);
            var password = generated ? GeneratePassword() : configuredPassword!;

            account = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true
            };

            var created = await userManager.CreateAsync(account, password);
            if (!created.Succeeded)
            {
                logger.LogWarning("The {Role} account {Email} could not be created: {Errors}",
                    role, email, string.Join("; ", created.Errors.Select(e => e.Description)));
                return;
            }

            if (generated)
            {
                // Printed once so a fresh database can be signed in to. Set the password
                // in user secrets to choose it yourself.
                logger.LogWarning("Created the {Role} account {Email} with the generated password {Password}. Sign in and change it from My account, or set a fixed password in user secrets before the first run.", role, email, password);
            }
        }

        if (!await userManager.IsInRoleAsync(account, role))
        {
            await userManager.AddToRoleAsync(account, role);
        }
    }

    /// <summary>
    /// A password that satisfies the identity rules above: letters and at least one
    /// digit, well over the six character minimum.
    /// </summary>
    private static string GeneratePassword()
    {
        return $"Gym-{Guid.NewGuid():N}"[..12] + "1a";
    }
}
