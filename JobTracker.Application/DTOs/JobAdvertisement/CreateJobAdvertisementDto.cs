using JobTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs.JobAdvertisement
{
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
}
