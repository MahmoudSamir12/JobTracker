using JobTracker.Domain.Common;
using JobTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Entities
{
    public class JobAdvertisement : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? SalaryRange { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Seen;
        public bool IsRemote { get; set; }
        public DateTime? PostedDate { get; set; }
        public DateTime? AppliedDate { get; set; }

        public int CompanyId { get; set; }
        public int CityId { get; set; }

        public Company Company { get; set; } = null!;
        public City City { get; set; } = null!;

        public ICollection<JobAdvertisementSource> Sources { get; set; }
            = new List<JobAdvertisementSource>();
        public ICollection<JobNote> Notes { get; set; }
            = new List<JobNote>();
    }
}
