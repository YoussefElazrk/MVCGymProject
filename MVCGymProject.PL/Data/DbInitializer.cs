using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCGymProject.DAL.Data;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Models.Identity;

namespace MVCGymProject.PL.Data;

/// <summary>
/// Applies the migrations, creates the roles and seeds the first admin account
/// the first time the site runs against an empty database.
/// </summary>
public static class DbInitializer
{
    public const string AdminRole = "Admin";
    public const string StaffRole = "Staff";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<GymDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbInitializer));

        await context.Database.MigrateAsync();

        foreach (var roleName in new[] { AdminRole, StaffRole })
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

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("SeedAdmin is not configured, no admin account was created.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "Gym",
                LastName = "Admin",
                EmailConfirmed = true
            };

            var created = await userManager.CreateAsync(admin, password);
            if (!created.Succeeded)
            {
                logger.LogWarning("The admin account could not be created: {Errors}",
                    string.Join("; ", created.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            await userManager.AddToRoleAsync(admin, AdminRole);
        }
    }
}
