using JobTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Entities
{
    public class JobSource : BaseEntity
    {
        public string Name { get; set; } = string.Empty;  // "LinkedIn", "Wuzzuf", "Bayt"
        public string? BaseUrl { get; set; }               // "https://www.linkedin.com"

        public ICollection<JobAdvertisementSource> JobAdvertisementSources { get; set; }
            = new List<JobAdvertisementSource>();
    }
}
