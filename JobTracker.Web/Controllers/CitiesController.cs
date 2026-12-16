using JobTracker.Application.DTOs.City;
using JobTracker.Application.Interfaces;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Controllers;

[Authorize]
public class CitiesController : Controller
{
    private readonly ICityService _cityService;
    private readonly ICountryService _countryService;
    private readonly ILogger<CitiesController> _logger;

    public CitiesController(
        ICityService cityService,
        ICountryService countryService,
        ILogger<CitiesController> logger)
    {
        _cityService = cityService;
        _countryService = countryService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(int page = 1, CancellationToken ct = default)
    {
        const int pageSize = 10;

        var result = await _cityService.GetPagedAsync(page, pageSize, ct);

        var viewModel = new PagedViewModel<CityViewModel>
        {
            Items = result.Items.Select(c => new CityViewModel
            {
                Id = c.Id,
                Name = c.Name,
                CountryId = c.CountryId,
                CountryName = c.CountryName
            }).ToList(),
            Pagination = PaginationViewModel.Create(result.TotalCount, page, pageSize)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var model = new CreateCityViewModel
        {
            Countries = await GetCountriesSelectListAsync(ct)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateCityViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            model.Countries = await GetCountriesSelectListAsync(ct);
            return View(model);
        }

        try
        {
            var dto = new CreateCityDto
            {
                Name = model.Name,
                CountryId = model.CountryId
            };

            await _cityService.CreateAsync(dto, ct);
            TempData["Success"] = $"City '{model.Name}' added successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create city.");
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            model.Countries = await GetCountriesSelectListAsync(ct);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var city = await _cityService.GetByIdAsync(id, ct);

        var model = new EditCityViewModel
        {
            Id = city.Id,
            Name = city.Name,
            CountryId = city.CountryId,
            Countries = await GetCountriesSelectListAsync(ct, city.CountryId)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditCityViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            model.Countries = await GetCountriesSelectListAsync(ct, model.CountryId);
            return View(model);
        }

        try
        {
            var dto = new UpdateCityDto
            {
                Id = model.Id,
                Name = model.Name,
                CountryId = model.CountryId
            };

            await _cityService.UpdateAsync(dto, ct);
            TempData["Success"] = $"City '{model.Name}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update city {Id}.", model.Id);
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            model.Countries = await GetCountriesSelectListAsync(ct, model.CountryId);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            await _cityService.DeleteAsync(id, ct);
            TempData["Success"] = "City deleted successfully.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete city {Id}.", id);
            TempData["Error"] = "Cannot delete this city. It may have companies or jobs linked to it.";
        }

        return RedirectToAction(nameof(Index));
    }

    // AJAX endpoint — called when user picks a country on the Job form
    [HttpGet]
    public async Task<IActionResult> GetByCountry(int countryId, CancellationToken ct)
    {
        var cities = await _cityService.GetByCountryAsync(countryId, ct);
        return Json(cities.Select(c => new { c.Id, c.Name }));
    }

    // ---------------------------------------------------------------
    private async Task<SelectList> GetCountriesSelectListAsync(
        CancellationToken ct, int selectedId = 0)
    {
        var countries = await _countryService.GetAllAsync(ct);
        return new SelectList(countries, "Id", "Name", selectedId);
    }
}