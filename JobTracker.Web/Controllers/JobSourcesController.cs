using JobTracker.Application.DTOs.JobSource;
using JobTracker.Application.Interfaces;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Web.Controllers;

[Authorize]
public class JobSourcesController : Controller
{
    private readonly IJobSourceService _jobSourceService;
    private readonly ILogger<JobSourcesController> _logger;

    public JobSourcesController(
        IJobSourceService jobSourceService,
        ILogger<JobSourcesController> logger)
    {
        _jobSourceService = jobSourceService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(int page = 1, CancellationToken ct = default)
    {
        const int pageSize = 10;

        var result = await _jobSourceService.GetPagedAsync(page, pageSize, ct);

        var viewModel = new PagedViewModel<JobSourceViewModel>
        {
            Items = result.Items.Select(s => new JobSourceViewModel
            {
                Id = s.Id,
                Name = s.Name,
                BaseUrl = s.BaseUrl
            }).ToList(),
            Pagination = PaginationViewModel.Create(result.TotalCount, page, pageSize)
        };

        return View(viewModel);
    }

    public IActionResult Create() => View(new CreateJobSourceViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateJobSourceViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _jobSourceService.CreateAsync(new CreateJobSourceDto
            {
                Name = model.Name,
                BaseUrl = model.BaseUrl
            }, ct);

            TempData["Success"] = $"Source '{model.Name}' added.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create job source.");
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var source = await _jobSourceService.GetByIdAsync(id, ct);

        return View(new EditJobSourceViewModel
        {
            Id = source.Id,
            Name = source.Name,
            BaseUrl = source.BaseUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditJobSourceViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _jobSourceService.UpdateAsync(new UpdateJobSourceDto
            {
                Id = model.Id,
                Name = model.Name,
                BaseUrl = model.BaseUrl
            }, ct);

            TempData["Success"] = $"Source '{model.Name}' updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update job source {Id}.", model.Id);
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            await _jobSourceService.DeleteAsync(id, ct);
            TempData["Success"] = "Source deleted.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete source {Id}.", id);
            TempData["Error"] = "Cannot delete this source. It may be linked to job ads.";
        }

        return RedirectToAction(nameof(Index));
    }
}