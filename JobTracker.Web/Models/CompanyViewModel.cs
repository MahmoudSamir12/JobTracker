using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace JobTracker.Web.Models;

public class CompanyViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? Description { get; set; }

    public string? Address { get; set; }
    public string? GoogleMapsUrl => !string.IsNullOrEmpty(Address)
        ? $"https://www.google.com/maps/search/{Uri.EscapeDataString(Address)}"
        : null;

    public string CityName { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public string? AreaName { get; set; }
}

public class CreateCompanyViewModel
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Url]
    public string? Website { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a country.")]
    public int CountryId { get; set; }

    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a city.")]
    public int CityId { get; set; }

    // Optional: 0 or empty means "no area"
    public int? AreaId { get; set; }

    public SelectList? Countries { get; set; }
    public SelectList? Cities { get; set; }
    public SelectList? Areas { get; set; }
}

public class EditCompanyViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Url]
    public string? Website { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a country.")]
    public int CountryId { get; set; }

    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a city.")]
    public int CityId { get; set; }

    // Optional: 0 or empty means "no area"
    public int? AreaId { get; set; }

    public SelectList? Countries { get; set; }
    public SelectList? Cities { get; set; }
    public SelectList? Areas { get; set; }
}