using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs.JobNote
{
    public class CreateJobNoteDto
    {
        public string Content { get; set; } = string.Empty;
        public int JobAdvertisementId { get; set; }
    }
}
