using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Country;

namespace HotelListing.Api.Contracts;

public interface ICountriesService 
{
    Task<GetCountryDto?> GetCountryByIdAsync(int id);
    Task<GetCountryDto> CreateCountryAsync(CreateCountryDto country);
    Task<IEnumerable<GetCountriesDto>> GetCountriesAsync();
    Task UpdateCountryAsync(int id, UpdateCountryDto updateCountry);
    Task DeleteCountryAsync(int id);
    Task<bool> CountryExistsAsync(int id);
}

//