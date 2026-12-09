using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCGymProject.BLL;
using MVCGymProject.DAL.Data;
using MVCGymProject.DAL.Models.Identity;
using MVCGymProject.DAL.Repositories.Classes;
using MVCGymProject.DAL.Repositories.Interfaces;
using MVCGymProject.PL.Data;

namespace MVCGymProject.PL;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        builder.Services.AddDbContext<GymDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddBusinessLayer();

        builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.User.RequireUniqueEmail = false;
                options.SignIn.RequireConfirmedAccount = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<GymDbContext>()
            .AddDefaultTokenProviders();

        // The management pages need the Admin role. A signed-in member who opens one
        // of them lands on AccessDenied instead of being asked to sign in again.
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy(AppRoles.AdminOnly, policy => policy.RequireRole(AppRoles.Admin));
        });

        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        // Roles and the first admin account. Skipped, with a warning, when the
        // database is not reachable, so the site still starts on a new machine.
        using (var scope = app.Services.CreateScope())
        {
            try
            {
                await DbInitializer.InitializeAsync(scope.ServiceProvider);
            }
            catch (Exception ex)
            {
                app.Logger.LogWarning(ex, "Could not reach the database, so migrations and seeding were skipped.");
            }
        }

        await app.RunAsync();
    }
}
