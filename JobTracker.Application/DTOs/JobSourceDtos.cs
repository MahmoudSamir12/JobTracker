using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs
{
    public class JobSourceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? BaseUrl { get; set; }
    }

    public class CreateJobSourceDto
    {
        public string Name { get; set; } = string.Empty;
        public string? BaseUrl { get; set; }
    }

    public class UpdateJobSourceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? BaseUrl { get; set; }
    }
}
