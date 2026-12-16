using JobTracker.Application.DTOs.Dashboard;
using JobTracker.Application.DTOs.JobAdvertisement;
using JobTracker.Application.DTOs.JobNote;
using JobTracker.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Models;

public class JobAdvertisementViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? SalaryRange { get; set; }
    public ApplicationStatus Status { get; set; }
    public string StatusLabel => Status.ToString();
    public bool IsRemote { get; set; }
    public DateTime? PostedDate { get; set; }
    public DateTime? AppliedDate { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public int NoteCount { get; set; }
    public List<JobAdSourceDto> Sources { get; set; } = new();
}

public class CreateJobAdvertisementViewModel
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? SalaryRange { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Seen;
    public bool IsRemote { get; set; }
    public DateTime? PostedDate { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a company.")]
    public int CompanyId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a country.")]
    public int CountryId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a city.")]
    public int CityId { get; set; }

    // Each source entry: SourceId + URL
    public List<JobAdSourceInputDto> Sources { get; set; } = new();

    public SelectList? Companies { get; set; }
    public SelectList? Countries { get; set; }
    public SelectList? Cities { get; set; }
    public SelectList? JobSources { get; set; }
    public SelectList? Statuses { get; set; }
}

public class EditJobAdvertisementViewModel
{
    public int Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? SalaryRange { get; set; }
    public ApplicationStatus Status { get; set; }
    public bool IsRemote { get; set; }
    public DateTime? PostedDate { get; set; }
    public DateTime? AppliedDate { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a company.")]
    public int CompanyId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a country.")]
    public int CountryId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue,
        ErrorMessage = "Please select a city.")]
    public int CityId { get; set; }

    public List<JobAdSourceInputDto> Sources { get; set; } = new();

    public SelectList? Companies { get; set; }
    public SelectList? Countries { get; set; }
    public SelectList? Cities { get; set; }
    public SelectList? JobSources { get; set; }
    public SelectList? Statuses { get; set; }
}

public class JobDetailViewModel
{
    public JobAdvertisementViewModel Job { get; set; } = new();
    public List<JobNoteDto> Notes { get; set; } = new();
    public string NewNoteContent { get; set; } = string.Empty;
}