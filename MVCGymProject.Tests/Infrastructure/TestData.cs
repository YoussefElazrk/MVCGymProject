using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using MVCGymProject.BLL.Mappings;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Models.Enums;

namespace MVCGymProject.Tests.Infrastructure;

/// <summary>Shared builders so each test only spells out the values it cares about.</summary>
public static class TestData
{
    public static IMapper Mapper { get; } = new MapperConfiguration(
        configuration => configuration.AddProfile<MappingProfile>(),
        NullLoggerFactory.Instance).CreateMapper();

    public static Member Member(int id, string email = "sara@example.com", string phone = "01012345678") => new()
    {
        Id = id,
        Name = "Sara Ali",
        Email = email,
        PhoneNumber = phone,
        DateOfBirth = new DateOnly(1998, 4, 12),
        Gender = Gender.Female,
        Address = new Address { BuildingNumber = 12, Street = "Nile Street", City = "Mansoura" },
        CreatedAt = DateTime.UtcNow.AddMonths(-2)
    };

    public static Plan Plan(int id, int durationDays = 30, decimal price = 500m, bool isActive = true) => new()
    {
        Id = id,
        Name = "Basic",
        Description = "Gym floor access during staffed hours.",
        DurationDays = durationDays,
        Price = price,
        IsActive = isActive,
        CreatedAt = DateTime.UtcNow.AddMonths(-3)
    };

    public static Membership Membership(int id, int memberId, int planId, DateTime endDate) => new()
    {
        Id = id,
        MemberId = memberId,
        PlanId = planId,
        EndDate = endDate,
        CreatedAt = DateTime.UtcNow.AddDays(-1)
    };

    public static Session Session(int id, DateTime start, DateTime end, int capacity = 10) => new()
    {
        Id = id,
        Description = "Morning yoga",
        Capacity = capacity,
        StartDate = start,
        EndDate = end,
        CategoryId = 1,
        TrainerId = 1,
        CreatedAt = DateTime.UtcNow.AddDays(-5)
    };

    public static Booking Booking(int id, int memberId, Session session, bool isAttended = false) => new()
    {
        Id = id,
        MemberId = memberId,
        SessionId = session.Id,
        Session = session,
        IsAttended = isAttended,
        CreatedAt = DateTime.UtcNow.AddDays(-2)
    };

    public static MemberCreateViewModel ValidMemberForm() => new()
    {
        Name = "Sara Ali",
        Email = "sara@example.com",
        PhoneNumber = "01012345678",
        DateOfBirth = new DateOnly(1998, 4, 12),
        Gender = Gender.Female,
        BuildingNumber = 12,
        Street = "Nile Street",
        City = "Mansoura",
        Height = 168,
        Weight = 60,
        BloodType = "O+"
    };
}
