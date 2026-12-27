using JobTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Entities
{
    public class City : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int CountryId { get; set; }

        public Country Country { get; set; } = null!;
        public ICollection<Area> Areas { get; set; } = new List<Area>();
        public ICollection<Company> Companies { get; set; } = new List<Company>();
        public ICollection<JobAdvertisement> JobAdvertisements { get; set; } = new List<JobAdvertisement>();
    }
}