namespace JobTracker.Web.Models;

public class CountryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? FlagEmoji { get; set; }
    public int CityCount { get; set; }
}

public class CreateCountryViewModel
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(3)]
    [System.ComponentModel.DataAnnotations.RegularExpression("^[A-Z]+$",
        ErrorMessage = "Code must be uppercase letters only.")]
    public string Code { get; set; } = string.Empty;

    public string? FlagEmoji { get; set; }
}

public class EditCountryViewModel
{
    public int Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(3)]
    [System.ComponentModel.DataAnnotations.RegularExpression("^[A-Z]+$",
        ErrorMessage = "Code must be uppercase letters only.")]
    public string Code { get; set; } = string.Empty;

    public string? FlagEmoji { get; set; }
}