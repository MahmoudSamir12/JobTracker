using JobTracker.Application.DTOs;
using JobTracker.Application.Interfaces;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Controllers;

[Authorize]
public class AreasController : Controller
{
    private readonly IAreaService _areaService;
    private readonly ICityService _cityService;
    private readonly ICountryService _countryService;
    private readonly ILogger<AreasController> _logger;

    public AreasController(
        IAreaService areaService,
        ICityService cityService,
        ICountryService countryService,
        ILogger<AreasController> logger)
    {
        _areaService = areaService;
        _cityService = cityService;
        _countryService = countryService;
        _logger = logger;
    }

    // Manage the areas of one city. Pick a country and a city, then add or delete areas.
    public async Task<IActionResult> Index(int countryId = 0, int cityId = 0, CancellationToken ct = default)
    {
        var model = new AreasPageViewModel { CountryId = countryId, CityId = cityId };

        // Coming from a city link: work out the country from the city
        if (cityId > 0)
        {
            var city = await _cityService.GetByIdAsync(cityId, ct);
            model.CountryId = city.CountryId;
            model.CityName = city.Name;
            model.Areas = (await _areaService.GetByCityAsync(cityId, ct)).ToList();
        }

        var countries = await _countryService.GetAllAsync(ct);
        model.Countries = new SelectList(countries, "Id", "Name", model.CountryId);

        var cities = model.CountryId > 0
            ? await _cityService.GetByCountryAsync(model.CountryId, ct)
            : new List<CityDto>();
        model.Cities = new SelectList(cities, "Id", "Name", model.CityId);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int cityId, string name, CancellationToken ct)
    {
        if (cityId <= 0 || string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Choose a city and type an area name.";
            return RedirectToAction(nameof(Index), new { cityId });
        }

        try
        {
            await _areaService.CreateAsync(new CreateAreaDto { Name = name, CityId = cityId }, ct);
            TempData["Success"] = $"Area '{name.Trim()}' added.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add area.");
            TempData["Error"] = "Could not add the area. Please try again.";
        }

        return RedirectToAction(nameof(Index), new { cityId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int cityId, CancellationToken ct)
    {
        try
        {
            await _areaService.DeleteAsync(id, ct);
            TempData["Success"] = "Area deleted. Companies that used it keep their city.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete area {Id}.", id);
            TempData["Error"] = "Could not delete the area.";
        }

        return RedirectToAction(nameof(Index), new { cityId });
    }

    // JSON for the Country > City > Area dropdowns: [{ "id": 1, "name": "Silicon Oasis" }]
    [HttpGet]
    public async Task<IActionResult> GetByCity(int cityId, CancellationToken ct)
    {
        if (cityId <= 0) return Json(Array.Empty<object>());
        var areas = await _areaService.GetByCityAsync(cityId, ct);
        return Json(areas.Select(a => new { id = a.Id, name = a.Name }));
    }
}