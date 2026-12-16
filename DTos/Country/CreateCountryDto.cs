using System.ComponentModel.DataAnnotations;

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

public record GetCountry(
    string Name,
    string ShortName);
    
public class UpdateCountryDto : CreateCountryDto
{
    [Required]
    public int Id { get; set; }
}

