using JobTracker.Application.DTOs.Dashboard;
using JobTracker.Application.Interfaces;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(
        IDashboardService dashboardService,
        ILogger<DashboardController> logger)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var stats = await _dashboardService.GetStatsAsync(ct);

        var viewModel = new DashboardViewModel
        {
            TotalJobs = stats.TotalJobs,
            TotalCompanies = stats.TotalCompanies,
            TotalCountries = stats.TotalCountries,
            AppliedCount = stats.AppliedCount,
            InterviewCount = stats.InterviewCount,
            OfferCount = stats.OfferCount,
            RejectedCount = stats.RejectedCount,
            StatusBreakdown = stats.StatusBreakdown,
            JobsByCountry = stats.JobsByCountry,
            TopCompanies = stats.TopCompanies
        };

        return View(viewModel);
    }
}