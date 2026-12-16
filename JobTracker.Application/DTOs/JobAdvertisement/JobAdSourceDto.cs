using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs.JobAdvertisement
{
    public class JobAdSourceDto
    {
        public int JobSourceId { get; set; }
        public string SourceName { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}
