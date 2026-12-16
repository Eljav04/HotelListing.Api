using System.ComponentModel.DataAnnotations;
using HotelListing.Api.DTos.Hotel;

namespace HotelListing.Api.DTos.Country;

public class CreateCountryDto
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }    
    
    [Required]
    [MaxLength(3)]
    public required string ShortName { get; set; }
}

public record GetCountriesDto(
    int Id,
    string Name,
    string ShortName);

public record GetCountryDto(
    int Id,
    string Name,
    string ShortName,
    List<GetHotelsDto> Hotels);
    

public class UpdateCountryDto : CreateCountryDto
{
    [Required]
    public int Id { get; set; }
}

