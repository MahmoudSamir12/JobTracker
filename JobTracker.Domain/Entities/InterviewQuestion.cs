using JobTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Entities
{
    public class InterviewQuestion : BaseEntity
    {
        public string Category { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public bool IsBuiltIn { get; set; } // true = seeded, false = user-added
    }
}
