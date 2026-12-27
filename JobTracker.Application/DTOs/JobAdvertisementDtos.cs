using JobTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs
{

    public class JobAdvertisementDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? SalaryRange { get; set; }
        public ApplicationStatus Status { get; set; }
        public bool IsRemote { get; set; }
        public DateTime? PostedDate { get; set; }
        public DateTime? AppliedDate { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public int NoteCount { get; set; }
        public List<JobAdSourceDto> Sources { get; set; } = new();
    }
    public class CreateJobAdvertisementDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? SalaryRange { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Seen;
        public bool IsRemote { get; set; }
        public DateTime? PostedDate { get; set; }
        public int CompanyId { get; set; }
        public int CityId { get; set; }
        public List<JobAdSourceInputDto> Sources { get; set; } = new();
    }

    public class UpdateJobAdvertisementDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? SalaryRange { get; set; }
        public ApplicationStatus Status { get; set; }
        public bool IsRemote { get; set; }
        public DateTime? PostedDate { get; set; }
        public DateTime? AppliedDate { get; set; }
        public int CompanyId { get; set; }
        public int CityId { get; set; }
        public List<JobAdSourceInputDto> Sources { get; set; } = new();
    }

    public class JobAdSourceDto
    {
        public int JobSourceId { get; set; }
        public string SourceName { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }

    public class JobAdSourceInputDto
    {
        public int JobSourceId { get; set; }
        public string Url { get; set; } = string.Empty;
    }

}
