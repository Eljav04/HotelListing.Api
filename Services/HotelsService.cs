using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Hotel;
using HotelListing.Api.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Services;

public class HotelsService(HotelListingDbContext context) : IHotelsService
{
    public async Task<IEnumerable<GetHotelDto>> GetHotelsAsync()
    {
        // SELECT * FROM Hotels LEFT JOIN Countries ON Hotels.CountryId = Countries.CountryId
        var hotels = await context.Hotels
            .Include(q => q.Country)
            .Select(h => new GetHotelDto(h.Id, h.Name, h.Address, h.Rating, h.CountryId, h.Country!.Name))
            .ToListAsync();
 
        return hotels;
    }

    public async Task<GetHotelDto?> GetHotelByIdAsync(int id)
    {
        var hotel = await context.Hotels
            .Where(h => h.Id == id)
            .Include(h => h.Country) // Eager loading the Country navigation property
            .Select(h => new GetHotelDto(h.Id, h.Name, h.Address, h.Rating,h.CountryId, h.Country!.Name))
            .FirstOrDefaultAsync();
        
        return hotel ?? null;
    }

    public async Task<GetHotelDto> CreateHotelAsync(CreateHotelDto dto)
    {
        Hotel newHotel = new Hotel()
        {
            Name = dto.Name,
            Address = dto.Address,
            Rating = dto.Rating,
            CountryId = dto.CountryId
        };
        context.Hotels.Add(newHotel);
        await context.SaveChangesAsync();
        
        return new GetHotelDto(
            newHotel.Id,
            newHotel.Name,
            newHotel.Address,
            newHotel.Rating,
            newHotel.CountryId,
            string.Empty);
    }

    public async Task UpdateHotelAsync(int id, UpdateHotelDto updateDto)
    {
        var hotel = await context.Hotels.FindAsync(id)
                      ?? throw new KeyNotFoundException("Hotel not found");
        hotel.Name = updateDto.Name;
        hotel.Address = updateDto.Address;
        hotel.Rating = updateDto.Rating;
        hotel.CountryId = updateDto.CountryId;
        
        context.Entry(hotel).State = EntityState.Modified;
        
        context.Hotels.Update(hotel);
        await context.SaveChangesAsync();
    }

    public async Task DeleteHotelAsync(int id)
    {
        var hotel = await context.Hotels
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync();
    }
    
    public async Task<bool> HotelExistsAsync(int id)
    {
        return await context.Hotels.AnyAsync(e => e.Id == id);
    }
}