using AutoMapper;
using MVCGymProject.BLL.DTOs;
using MVCGymProject.BLL.ViewModels;
using MVCGymProject.DAL.Models;

namespace MVCGymProject.BLL.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        AddressMaps();
        MemberMaps();
        TrainerMaps();
        SessionMaps();
        PlanMaps();
        MembershipMaps();
        BookingMaps();
    }

    private void AddressMaps()
    {
        CreateMap<Address, AddressDto>();
    }

    private void MemberMaps()
    {
        CreateMap<Member, MemberDto>()
            .ForMember(d => d.JoinDate, o => o.MapFrom(s => s.CreatedAt))
            .ForMember(d => d.CurrentPlanName, o => o.Ignore())
            .ForMember(d => d.HasActiveMembership, o => o.Ignore());

        CreateMap<Member, MemberDetailsDto>()
            .IncludeBase<Member, MemberDto>()
            .ForMember(d => d.HealthRecord, o => o.MapFrom(s => s.HealthRecord))
            .ForMember(d => d.ActiveMembership, o => o.Ignore())
            .ForMember(d => d.Memberships, o => o.Ignore())
            .ForMember(d => d.Bookings, o => o.Ignore());

        CreateMap<HealthRecord, HealthRecordDto>()
            .ForMember(d => d.LastUpdate, o => o.MapFrom(s => s.UpdatedAt ?? s.CreatedAt));

        CreateMap<MemberCreateViewModel, Member>()
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.HealthRecord, o => o.MapFrom(s => new HealthRecord
            {
                Height = s.Height ?? 0,
                Weight = s.Weight ?? 0,
                BloodType = s.BloodType,
                Note = s.Note
            }))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth ?? default))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.Memberships, o => o.Ignore())
            .ForMember(d => d.Bookings, o => o.Ignore());

        CreateMap<MemberEditViewModel, Member>()
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth ?? default))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.HealthRecord, o => o.Ignore())
            .ForMember(d => d.Memberships, o => o.Ignore())
            .ForMember(d => d.Bookings, o => o.Ignore());

        CreateMap<Member, MemberEditViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
    }

    private void TrainerMaps()
    {
        CreateMap<Trainer, TrainerDto>()
            .ForMember(d => d.HireDate, o => o.MapFrom(s => s.CreatedAt))
            .ForMember(d => d.SessionsCount, o => o.MapFrom(s => s.Sessions.Count));

        CreateMap<Trainer, TrainerDetailsDto>()
            .ForMember(d => d.HireDate, o => o.MapFrom(s => s.CreatedAt))
            .ForMember(d => d.SessionsCount, o => o.MapFrom(s => s.Sessions.Count))
            .ForMember(d => d.UpcomingSessions, o => o.Ignore())
            .ForMember(d => d.FinishedSessionsCount, o => o.Ignore());

        CreateMap<TrainerCreateViewModel, Trainer>()
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth ?? default))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.Sessions, o => o.Ignore());

        CreateMap<TrainerEditViewModel, Trainer>()
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth ?? default))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.Sessions, o => o.Ignore());

        CreateMap<Trainer, TrainerEditViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
    }

    private void SessionMaps()
    {
        CreateMap<Session, SessionDto>()
            .ForMember(d => d.TrainerName, o => o.MapFrom(s => s.Trainer.Name))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.CategoryName))
            .ForMember(d => d.BookedCount, o => o.MapFrom(s => s.Bookings.Count));

        CreateMap<Session, SessionDetailsDto>()
            .ForMember(d => d.TrainerName, o => o.MapFrom(s => s.Trainer.Name))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.CategoryName))
            .ForMember(d => d.BookedCount, o => o.MapFrom(s => s.Bookings.Count))
            .ForMember(d => d.Bookings, o => o.Ignore());

        CreateMap<Category, CategoryDto>();

        CreateMap<SessionCreateViewModel, Session>()
            .ForMember(d => d.Capacity, o => o.MapFrom(s => s.Capacity ?? 0))
            .ForMember(d => d.StartDate, o => o.MapFrom(s => s.StartDate ?? default))
            .ForMember(d => d.EndDate, o => o.MapFrom(s => s.EndDate ?? default))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.Trainer, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.Bookings, o => o.Ignore());

        CreateMap<SessionEditViewModel, Session>()
            .ForMember(d => d.Capacity, o => o.MapFrom(s => s.Capacity ?? 0))
            .ForMember(d => d.StartDate, o => o.MapFrom(s => s.StartDate ?? default))
            .ForMember(d => d.EndDate, o => o.MapFrom(s => s.EndDate ?? default))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.Trainer, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.Bookings, o => o.Ignore());

        CreateMap<Session, SessionEditViewModel>();
    }

    private void PlanMaps()
    {
        CreateMap<Plan, PlanDto>()
            .ForMember(d => d.TotalMembershipsCount, o => o.MapFrom(s => s.Memberships.Count))
            .ForMember(d => d.ActiveMembershipsCount,
                o => o.MapFrom(s => s.Memberships.Count(m => m.EndDate > DateTime.UtcNow)));

        CreateMap<Plan, PlanDetailsDto>()
            .ForMember(d => d.TotalMembershipsCount, o => o.MapFrom(s => s.Memberships.Count))
            .ForMember(d => d.ActiveMembershipsCount,
                o => o.MapFrom(s => s.Memberships.Count(m => m.EndDate > DateTime.UtcNow)))
            .ForMember(d => d.Memberships, o => o.Ignore());

        CreateMap<PlanEditViewModel, Plan>()
            .ForMember(d => d.DurationDays, o => o.MapFrom(s => s.DurationDays ?? 0))
            .ForMember(d => d.Price, o => o.MapFrom(s => s.Price ?? 0))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.Ignore())
            .ForMember(d => d.Memberships, o => o.Ignore());

        CreateMap<Plan, PlanEditViewModel>();
    }

    private void MembershipMaps()
    {
        CreateMap<Membership, MembershipDto>()
            .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name))
            .ForMember(d => d.PlanPrice, o => o.MapFrom(s => s.Plan.Price))
            .ForMember(d => d.PlanDurationDays, o => o.MapFrom(s => s.Plan.DurationDays))
            .ForMember(d => d.StartDate, o => o.MapFrom(s => s.CreatedAt));
    }

    private void BookingMaps()
    {
        CreateMap<Booking, BookingDto>()
            .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
            .ForMember(d => d.SessionDescription, o => o.MapFrom(s => s.Session.Description))
            .ForMember(d => d.StartDate, o => o.MapFrom(s => s.Session.StartDate))
            .ForMember(d => d.EndDate, o => o.MapFrom(s => s.Session.EndDate))
            .ForMember(d => d.BookingDate, o => o.MapFrom(s => s.CreatedAt));
    }
}
