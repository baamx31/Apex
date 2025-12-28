using AutoMapper;
using Apex.Catering.Dtos;
using Apex.Catering.Models;

namespace Apex.Catering.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // FOOD ITEMS
        CreateMap<FoodItem, FoodItemDto>();
        CreateMap<CreateFoodItemDto, FoodItem>();
        CreateMap<UpdateFoodItemDto, FoodItem>();

        // MENUS (include items)
        CreateMap<Menu, MenuDto>()
            .ForMember(dest => dest.Items,
                opt => opt.MapFrom(src =>
                    src.MenuFoodItems.Select(mf => mf.FoodItem)));

        // BOOKINGS
        CreateMap<FoodBooking, BookingDto>();
        CreateMap<CreateBookingDto, FoodBooking>();
        CreateMap<UpdateBookingDto, FoodBooking>();
    }
}
