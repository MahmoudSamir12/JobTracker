using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.DTOs.Dashboard
{
    public class DashboardStatsDto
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

    public class StatusCountDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class CountryJobCountDto
    {
        public string Country { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class CompanyJobCountDto
    {
        public string Company { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
