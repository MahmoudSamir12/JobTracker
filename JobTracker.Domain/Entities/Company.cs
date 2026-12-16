using JobTracker.Domain.Common;
using JobTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Entities
{
    public class Company : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? Description { get; set; }

        public string? Address { get; set; }
        
        public int CityId { get; set; }
        public City City { get; set; } = null!;
        public ICollection<JobAdvertisement> JobAdvertisements { get; set; } = new List<JobAdvertisement>();
    }
}
