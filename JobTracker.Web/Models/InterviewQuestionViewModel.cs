using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Models
{
    public class InterviewQuestionViewModel
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public bool IsBuiltIn { get; set; }
    }

    public class InterviewQuestionsPageViewModel
    {
        public List<InterviewQuestionViewModel> Questions { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public string SelectedCategory { get; set; } = string.Empty;
        public PaginationViewModel Pagination { get; set; } = new();
        public int TotalCount => Pagination.TotalCount;
        public int BuiltInCount { get; set; }
        public int CustomCount { get; set; }
    }

    public class CreateInterviewQuestionViewModel
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string Category { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MaxLength(1000)]
        public string Question { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MaxLength(5000)]
        public string Answer { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Difficulty { get; set; } = "Medium";

        public List<string> Categories { get; set; } = new();
        public SelectList? Difficulties { get; set; }
    }

    public class EditInterviewQuestionViewModel
    {
        public int Id { get; set; }
        public bool IsBuiltIn { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string Category { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MaxLength(1000)]
        public string Question { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MaxLength(5000)]
        public string Answer { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Difficulty { get; set; } = "Medium";

        public List<string> Categories { get; set; } = new();
        public SelectList? Difficulties { get; set; }
    }
}
