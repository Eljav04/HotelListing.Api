using HotelListing.Api.DTOs.Hotel;

namespace HotelListing.Api.Contracts;

public interface IHotelsService 
{
    Task<GetHotelDto?> GetHotelByIdAsync(int id);
    Task<GetHotelDto> CreateHotelAsync(CreateHotelDto country);
    Task<IEnumerable<GetHotelDto>> GetHotelsAsync();
    Task UpdateHotelAsync(int id, UpdateHotelDto updateHotel);
    Task DeleteHotelAsync(int id);
    Task<bool> HotelExistsAsync(int id);
}