using Microsoft.Extensions.DependencyInjection;
using MVCGymProject.BLL.Mappings;
using MVCGymProject.BLL.Services.Classes;
using MVCGymProject.BLL.Services.Interfaces;

namespace MVCGymProject.BLL;

/// <summary>
/// One place where the business layer is wired into the application.
/// The presentation layer only calls AddBusinessLayer().
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(_ => { }, typeof(MappingProfile).Assembly);

        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<ITrainerService, TrainerService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<IMembershipService, MembershipService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
