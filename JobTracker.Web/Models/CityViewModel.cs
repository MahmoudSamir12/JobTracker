using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Models;

public class CityViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
}

public class CreateCityViewModel
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a country.")]
    public int CountryId { get; set; }

    public SelectList? Countries { get; set; }
}

public class EditCityViewModel
{
    public int Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a country.")]
    public int CountryId { get; set; }

    public SelectList? Countries { get; set; }
}