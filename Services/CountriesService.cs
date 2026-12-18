using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Country;
using HotelListing.Api.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Services;

public class CountriesService(HotelListingDbContext context) : ICountriesService
{
    public async Task<IEnumerable<GetCountriesDto>> GetCountriesAsync()
    {
        return await context.Countries
            .Select(c => new GetCountriesDto(
                c.Id, c.Name, c.ShortName))
            .ToListAsync();
    }

    public async Task<GetCountryDto?> GetCountryByIdAsync(int id)
    {
        var country = await context.Countries
            .Where(c => c.Id == id)
            .Select(c => new GetCountryDto(
                c.Id,
                c.Name,
                c.ShortName,
                c.Hotels.Select(h => new GetHotelDto(
                    h.Id,
                    h.Name,
                    h.Address,
                    h.Rating,
                    c.Id,
                    c.Name
                )).ToList()
            ))
            .FirstOrDefaultAsync();

        return country ?? null;
    }

    public async Task<GetCountryDto> CreateCountryAsync(CreateCountryDto createDto)
    {
        Country newCountry = new Country()
        {
            Name = createDto.Name,
            ShortName = createDto.ShortName,
        };
        context.Countries.Add(newCountry);
        await context.SaveChangesAsync();
        
        return new GetCountryDto(
            newCountry.Id,
            newCountry.Name,
            newCountry.ShortName,
            []);
    }

    public async Task UpdateCountryAsync(int id, UpdateCountryDto updateCountry)
    {
        var country = await context.Countries.FindAsync(id)
                      ?? throw new KeyNotFoundException("Country not found");
        country.Name = updateCountry.Name;
        country.ShortName = updateCountry.ShortName;
        context.Countries.Update(country);
        await context.SaveChangesAsync();
    }

    public async Task DeleteCountryAsync(int id)
    {
        var country = await context.Countries.FindAsync(id)
                      ?? throw new KeyNotFoundException("Country not found");

        context.Countries.Remove(country);
        await context.SaveChangesAsync();
    }
    
    public async Task<bool> CountryExistsAsync(int id)
    {
        return await context.Countries.AnyAsync(e => e.Id == id);
    }
}