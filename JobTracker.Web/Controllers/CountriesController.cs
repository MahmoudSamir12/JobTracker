using JobTracker.Application.DTOs.Country;
using JobTracker.Application.Interfaces;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Web.Controllers;

[Authorize]
public class CountriesController : Controller
{
    private readonly ICountryService _countryService;
    private readonly ILogger<CountriesController> _logger;

    public CountriesController(
        ICountryService countryService,
        ILogger<CountriesController> logger)
    {
        _countryService = countryService;
        _logger = logger;
    }

    // GET: /Countries
    public async Task<IActionResult> Index(int page = 1, CancellationToken ct = default)
    {
        const int pageSize = 10;

        var result = await _countryService.GetPagedAsync(page, pageSize, ct);

        var viewModel = new PagedViewModel<CountryViewModel>
        {
            Items = result.Items.Select(c => new CountryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                FlagEmoji = c.FlagEmoji,
                CityCount = c.CityCount
            }).ToList(),
            Pagination = PaginationViewModel.Create(result.TotalCount, page, pageSize)
        };

        return View(viewModel);
    }

    // GET: /Countries/Create
    public IActionResult Create() => View(new CreateCountryViewModel());

    // POST: /Countries/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateCountryViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var dto = new CreateCountryDto
            {
                Name = model.Name,
                Code = model.Code.ToUpperInvariant(),
                FlagEmoji = model.FlagEmoji
            };

            await _countryService.CreateAsync(dto, ct);
            TempData["Success"] = $"Country '{model.Name}' added successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create country.");
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            return View(model);
        }
    }

    // GET: /Countries/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var country = await _countryService.GetByIdAsync(id, ct);

        var model = new EditCountryViewModel
        {
            Id = country.Id,
            Name = country.Name,
            Code = country.Code,
            FlagEmoji = country.FlagEmoji
        };

        return View(model);
    }

    // POST: /Countries/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditCountryViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var dto = new UpdateCountryDto
            {
                Id = model.Id,
                Name = model.Name,
                Code = model.Code.ToUpperInvariant(),
                FlagEmoji = model.FlagEmoji
            };

            await _countryService.UpdateAsync(dto, ct);
            TempData["Success"] = $"Country '{model.Name}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update country {Id}.", model.Id);
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            return View(model);
        }
    }

    // POST: /Countries/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            await _countryService.DeleteAsync(id, ct);
            TempData["Success"] = "Country deleted successfully.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete country {Id}.", id);
            TempData["Error"] = "Cannot delete this country. It may have cities linked to it.";
        }

        return RedirectToAction(nameof(Index));
    }
}