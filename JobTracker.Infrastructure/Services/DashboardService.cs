using JobTracker.Application.DTOs.Dashboard;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Enums;
using JobTracker.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMemoryCache _cache;
        private readonly ILogger<DashboardService> _logger;
        private const string CacheKey = "dashboard_stats";

        public DashboardService(IUnitOfWork uow, IMemoryCache cache, ILogger<DashboardService> logger)
        {
            _uow = uow;
            _cache = cache;
            _logger = logger;
        }

        public async Task<DashboardStatsDto> GetStatsAsync(CancellationToken ct = default)
        {
            if (_cache.TryGetValue(CacheKey, out DashboardStatsDto? cached) && cached is not null)
            {
                _logger.LogInformation("Dashboard stats loaded from cache.");
                return cached;
            }

            var jobs = await _uow.JobAdvertisements.GetAllAsync(ct);
            var companies = await _uow.Companies.GetAllAsync(ct);
            var countries = await _uow.Countries.GetAllAsync(ct);

            var stats = new DashboardStatsDto
            {
                TotalJobs = jobs.Count,
                TotalCompanies = companies.Count,
                TotalCountries = countries.Count,
                AppliedCount = jobs.Count(j => j.Status == ApplicationStatus.Applied),
                InterviewCount = jobs.Count(j => j.Status == ApplicationStatus.Interview),
                OfferCount = jobs.Count(j => j.Status == ApplicationStatus.Offer),
                RejectedCount = jobs.Count(j => j.Status == ApplicationStatus.Rejected),

                StatusBreakdown = Enum.GetValues<ApplicationStatus>()
                    .Select(s => new StatusCountDto
                    {
                        Status = s.ToString(),
                        Count = jobs.Count(j => j.Status == s)
                    })
                    .ToList(),

                TopCompanies = companies
                    .Select(c => new CompanyJobCountDto
                    {
                        Company = c.Name,
                        Count = jobs.Count(j => j.CompanyId == c.Id)
                    })
                    .OrderByDescending(x => x.Count)
                    .Take(5)
                    .ToList()
            };

            // Cache for 5 minutes — short enough to reflect new job entries quickly
            _cache.Set(CacheKey, stats, TimeSpan.FromMinutes(5));
            _logger.LogInformation("Dashboard stats computed and cached.");

            return stats;
        }
    }
}
