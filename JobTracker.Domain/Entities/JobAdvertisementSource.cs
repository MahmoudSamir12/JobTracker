using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Entities
{
    // This is the join table between JobAdvertisement and JobSource
    // It also stores the direct URL to the specific ad on that platform
public class JobAdvertisementSource
    {
        public int JobAdvertisementId { get; set; }
        public int JobSourceId { get; set; }
        public string Url { get; set; } = string.Empty;

        public JobAdvertisement JobAdvertisement { get; set; } = null!;
        public JobSource JobSource { get; set; } = null!;
    }
}
