using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs.JobSource
{
    public class CreateJobSourceDto
    {
        public string Name { get; set; } = string.Empty;
        public string? BaseUrl { get; set; }
    }
}
