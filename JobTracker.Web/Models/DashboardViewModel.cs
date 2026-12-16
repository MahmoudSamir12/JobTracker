using JobTracker.Application.DTOs.Dashboard;

namespace JobTracker.Web.Models
{
    public class DashboardViewModel
    {
        public int TotalJobs { get; set; }
        public int TotalCompanies { get; set; }
        public int TotalCountries { get; set; }
        public int AppliedCount { get; set; }
        public int InterviewCount { get; set; }
        public int OfferCount { get; set; }
        public int RejectedCount { get; set; }
        public List<StatusCountDto> StatusBreakdown { get; set; } = new();
        public List<CountryJobCountDto> JobsByCountry { get; set; } = new();
        public List<CompanyJobCountDto> TopCompanies { get; set; } = new();
    }
}
