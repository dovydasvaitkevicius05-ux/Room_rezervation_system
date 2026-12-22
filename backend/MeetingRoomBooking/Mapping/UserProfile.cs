
using AutoMapper;
using MeetingRoomBooking.DTOs.Users;
using MeetingRoomBooking.Models;

namespace MeetingRoomBooking.Mapping;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(
                dest => dest.ReservationIds,
                opt => opt.Ignore());

        CreateMap<CreateUserDto, User>();

        CreateMap<UpdateUserDto, User>();
    }
}
