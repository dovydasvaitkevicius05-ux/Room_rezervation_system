using AutoMapper;
using MeetingRoomBooking.DTOs.Reservations;
using MeetingRoomBooking.Models;

namespace MeetingRoomBooking.Mapping;

public class ReservationProfile : Profile
{
    public ReservationProfile()
    {
        CreateMap<Reservation, ReservationDto>();

        CreateMap<CreateReservationDto, Reservation>();

        CreateMap<UpdateReservationDto, Reservation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}