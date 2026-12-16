using JobTracker.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Domain.Entities
{
    public class UserProfile : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty; // primary lookup key
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? JobTitle { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? GitHubUrl { get; set; }
        public string? Bio { get; set; }
        public string? YearsOfExp { get; set; }
        public string? Skills { get; set; }
    }
}
