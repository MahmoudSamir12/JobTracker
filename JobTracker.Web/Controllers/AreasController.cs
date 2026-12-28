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

    // Manage the areas of one city: pick a country and a city, search, add or delete areas.
    public async Task<IActionResult> Index(
        int countryId = 0, int cityId = 0, string? search = null, int page = 1,
        CancellationToken ct = default)
    {
        const int pageSize = 12;
        page = Math.Max(1, page);
        search = search?.Trim();

        var model = new AreasPageViewModel
        {
            CountryId = countryId,
            CityId = cityId,
            Search = search ?? string.Empty
        };

        // Coming from a city link: work out the country from the city
        if (cityId > 0)
        {
            var city = await _cityService.GetByIdAsync(cityId, ct);
            model.CountryId = city.CountryId;
            model.CityName = city.Name;

            var all = await _areaService.GetByCityAsync(cityId, ct);   // already sorted by name
            model.TotalInCity = all.Count;

            IEnumerable<AreaDto> filtered = all;
            if (!string.IsNullOrEmpty(search))
            {
                // Every word must appear in the name: "silicon oasis" finds "Dubai Silicon Oasis"
                var words = search.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                filtered = all.Where(a => words.All(w => a.Name.Contains(w, StringComparison.OrdinalIgnoreCase)));
            }

            var list = filtered.ToList();
            var lastPage = Math.Max(1, (int)Math.Ceiling(list.Count / (double)pageSize));
            page = Math.Min(page, lastPage);

            model.Areas = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            model.Pagination = PaginationViewModel.Create(list.Count, page, pageSize);
        }

        var countries = await _countryService.GetAllAsync(ct);
        model.Countries = new SelectList(countries, "Id", "Name", model.CountryId);

        var cities = model.CountryId > 0
            ? await _cityService.GetByCountryAsync(model.CountryId, ct)
            : new List<Application.DTOs.CityDto>();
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