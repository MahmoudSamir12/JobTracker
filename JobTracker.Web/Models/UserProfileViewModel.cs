using JobTracker.Web.Services;
using System.ComponentModel.DataAnnotations;

namespace JobTracker.Web.Models
{
    public class UserProfileViewModel
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? JobTitle { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? GitHubUrl { get; set; }
        public string? Bio { get; set; }
        public string? YearsOfExp { get; set; }
        public string? Skills { get; set; }

        // The uploaded CV (null when none)
        public CvInfo? Cv { get; set; }

        // Computed for display
        public string Initials => string.IsNullOrEmpty(FullName)
            ? "?"
            : string.Concat(FullName.Split(' ')
                .Where(w => !string.IsNullOrEmpty(w))
                .Take(2)
                .Select(w => w[0].ToString().ToUpper()));
    }

    public class EditUserProfileViewModel
    {
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Phone { get; set; }

        [MaxLength(200)]
        public string? JobTitle { get; set; }

        [Url]
        [MaxLength(300)]
        public string? LinkedInUrl { get; set; }

        [Url]
        [MaxLength(300)]
        public string? GitHubUrl { get; set; }

        [MaxLength(1000)]
        public string? Bio { get; set; }

        [MaxLength(20)]
        public string? YearsOfExp { get; set; }

        [MaxLength(2000)]
        public string? Skills { get; set; }
    }
}