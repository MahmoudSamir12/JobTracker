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
}

public class CreateCompanyViewModel
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Url]
    public string? Website { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a country.")]
    public int CountryId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a city.")]
    public int CityId { get; set; }

    public SelectList? Countries { get; set; }
    public SelectList? Cities { get; set; }
}

public class EditCompanyViewModel
{
    public int Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Url]
    public string? Website { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a country.")]
    public int CountryId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a city.")]
    public int CityId { get; set; }

    public SelectList? Countries { get; set; }
    public SelectList? Cities { get; set; }
}