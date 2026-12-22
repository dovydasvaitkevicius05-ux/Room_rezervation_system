using AutoMapper;
using MeetingRoomBooking.DTOs.Rooms;
using MeetingRoomBooking.Models;

namespace MeetingRoomBooking.Mapping;

public class RoomProfile : Profile
{
    public RoomProfile()
    {
        // Room -> RoomDto
        CreateMap<Room, RoomDto>()
            .ForMember(
                dest => dest.Capacity,
                opt => opt.MapFrom(src => src.MaxCapacity));

        // CreateRoomDto -> Room
        CreateMap<CreateRoomDto, Room>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // UpdateRoomDto -> Room
        CreateMap<UpdateRoomDto, Room>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}