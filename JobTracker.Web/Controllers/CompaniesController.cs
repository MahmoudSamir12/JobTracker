using JobTracker.Application.DTOs;
using JobTracker.Application.Interfaces;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Controllers;

[Authorize]
public class CompaniesController : Controller
{
    private readonly ICompanyService _companyService;
    private readonly ICountryService _countryService;
    private readonly ICityService _cityService;
    private readonly IAreaService _areaService;
    private readonly IJobAdvertisementService _jobService;
    private readonly ILogger<CompaniesController> _logger;

    public CompaniesController(
        ICompanyService companyService,
        ICountryService countryService,
        ICityService cityService,
        IAreaService areaService,
        IJobAdvertisementService jobService,
        ILogger<CompaniesController> logger)
    {
        _companyService = companyService;
        _countryService = countryService;
        _cityService = cityService;
        _areaService = areaService;
        _jobService = jobService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string search = "", int page = 1, CancellationToken ct = default)
    {
        const int pageSize = 10;
        page = Math.Max(1, page);
        search = (search ?? "").Trim();

        List<CompanyDto> items;
        int totalCount;

        if (string.IsNullOrEmpty(search))
        {
            var result = await _companyService.GetPagedAsync(page, pageSize, search, ct);
            items = result.Items.ToList();
            totalCount = result.TotalCount;
        }
        else
        {
            // Search across all companies. Every word must appear somewhere in
            // the name, city, country or address ("silicon oasis" finds
            // "Dubai Silicon Oasis, Dubai").
            var all = await _companyService.GetAllAsync(ct);
            var words = search.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var filtered = all.Where(c =>
            {
                var text = $"{c.Name} {c.AreaName} {c.CityName} {c.CountryName} {c.Address}";
                return words.All(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));
            }).ToList();

            totalCount = filtered.Count;
            var lastPage = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            page = Math.Min(page, lastPage);
            items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }

        var viewModel = new PagedViewModel<CompanyViewModel>
        {
            Items = items.Select(c => new CompanyViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Website = c.Website,
                Description = c.Description,
                CityName = c.CityName,
                CountryName = c.CountryName,
                AreaName = c.AreaName,
                Address = c.Address
            }).ToList(),
            Pagination = PaginationViewModel.Create(totalCount, page, pageSize)
        };

        ViewBag.Search = search;
        return View(viewModel);
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var model = new CreateCompanyViewModel
        {
            Countries = await GetCountriesSelectListAsync(ct)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateCompanyViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            model.Countries = await GetCountriesSelectListAsync(ct);
            model.Cities = await GetCitiesSelectListAsync(model.CountryId, ct);
            model.Areas = await GetAreasSelectListAsync(model.CityId, ct, model.AreaId ?? 0);
            return View(model);
        }

        model.Name = model.Name.Trim();

        var duplicate = await FindDuplicateAsync(model.Name, model.CityId, null, ct);
        if (duplicate != null)
        {
            ModelState.AddModelError(nameof(model.Name),
                $"\"{duplicate.Name}\" is already in your companies for this city.");
            ViewBag.ExistingCompanyId = duplicate.Id;
            model.Countries = await GetCountriesSelectListAsync(ct, model.CountryId);
            model.Cities = await GetCitiesSelectListAsync(model.CountryId, ct, model.CityId);
            model.Areas = await GetAreasSelectListAsync(model.CityId, ct, model.AreaId ?? 0);
            return View(model);
        }

        try
        {
            var dto = new CreateCompanyDto
            {
                Name = model.Name,
                Website = model.Website,
                Description = model.Description,
                CityId = model.CityId,
                AreaId = NormalizeArea(model.AreaId),
                Address = model.Address,
                Email = Clean(model.Email),
                Phone = Clean(model.Phone)
            };

            var created = await _companyService.CreateAsync(dto, ct);
            TempData["Success"] = $"Company '{model.Name}' added successfully.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create company.");
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            model.Countries = await GetCountriesSelectListAsync(ct);
            model.Cities = await GetCitiesSelectListAsync(model.CountryId, ct);
            model.Areas = await GetAreasSelectListAsync(model.CityId, ct, model.AreaId ?? 0);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var company = await _companyService.GetByIdAsync(id, ct);

        // Look up the city to get CountryId for the cascading dropdown
        var city = await _cityService.GetByIdAsync(company.CityId, ct);

        var model = new EditCompanyViewModel
        {
            Id = company.Id,
            Name = company.Name,
            Website = company.Website,
            Description = company.Description,
            Address = company.Address,
            Email = company.Email,
            Phone = company.Phone,
            CityId = company.CityId,
            AreaId = company.AreaId,
            CountryId = city.CountryId,
            Countries = await GetCountriesSelectListAsync(ct, city.CountryId),
            Cities = await GetCitiesSelectListAsync(city.CountryId, ct, company.CityId),
            Areas = await GetAreasSelectListAsync(company.CityId, ct, company.AreaId ?? 0)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditCompanyViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            model.Countries = await GetCountriesSelectListAsync(ct, model.CountryId);
            model.Cities = await GetCitiesSelectListAsync(model.CountryId, ct, model.CityId);
            model.Areas = await GetAreasSelectListAsync(model.CityId, ct, model.AreaId ?? 0);
            return View(model);
        }

        model.Name = model.Name.Trim();

        var duplicate = await FindDuplicateAsync(model.Name, model.CityId, model.Id, ct);
        if (duplicate != null)
        {
            ModelState.AddModelError(nameof(model.Name),
                $"\"{duplicate.Name}\" is already in your companies for this city.");
            ViewBag.ExistingCompanyId = duplicate.Id;
            model.Countries = await GetCountriesSelectListAsync(ct, model.CountryId);
            model.Cities = await GetCitiesSelectListAsync(model.CountryId, ct, model.CityId);
            model.Areas = await GetAreasSelectListAsync(model.CityId, ct, model.AreaId ?? 0);
            return View(model);
        }

        try
        {
            var dto = new UpdateCompanyDto
            {
                Id = model.Id,
                Name = model.Name,
                Website = model.Website,
                Description = model.Description,
                Address = model.Address,
                CityId = model.CityId,
                AreaId = NormalizeArea(model.AreaId),
                Email = Clean(model.Email),
                Phone = Clean(model.Phone)
            };

            await _companyService.UpdateAsync(dto, ct);
            TempData["Success"] = $"Company '{model.Name}' updated successfully.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update company {Id}.", model.Id);
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            model.Countries = await GetCountriesSelectListAsync(ct, model.CountryId);
            model.Cities = await GetCitiesSelectListAsync(model.CountryId, ct, model.CityId);
            model.Areas = await GetAreasSelectListAsync(model.CityId, ct, model.AreaId ?? 0);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            await _companyService.DeleteAsync(id, ct);
            TempData["Success"] = "Company deleted successfully.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete company {Id}.", id);
            TempData["Error"] = "Cannot delete this company. It may have job ads linked to it.";
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var company = await _companyService.GetByIdAsync(id, ct);

        // GetByIdAsync does not always fill the city and country names,
        // so look them up when they are empty.
        var cityName = company.CityName;
        var countryName = company.CountryName;

        if (string.IsNullOrWhiteSpace(cityName) || string.IsNullOrWhiteSpace(countryName))
        {
            var city = await _cityService.GetByIdAsync(company.CityId, ct);
            if (string.IsNullOrWhiteSpace(cityName))
                cityName = city.Name;

            if (string.IsNullOrWhiteSpace(countryName))
            {
                var countries = await _countryService.GetAllAsync(ct);
                countryName = countries.FirstOrDefault(x => x.Id == city.CountryId)?.Name ?? string.Empty;
            }
        }

        var viewModel = new CompanyViewModel
        {
            Id = company.Id,
            Name = company.Name,
            Website = company.Website,
            Description = company.Description,
            CityName = cityName ?? string.Empty,
            CountryName = countryName ?? string.Empty,
            AreaName = company.AreaName,
            Address = company.Address,
            Email = company.Email,
            Phone = company.Phone
        };

        // Jobs saved for this company, newest first. The page shows them in a "Jobs at ..." card.
        var relatedJobs = new List<JobAdvertisementViewModel>();
        try
        {
            var allJobs = await _jobService.GetPagedAsync(1, 1000, null, ct);
            relatedJobs = allJobs.Items
                .Where(j => j.CompanyId == id)
                .OrderByDescending(j => j.Id)
                .Select(j => new JobAdvertisementViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    SalaryRange = j.SalaryRange,
                    Status = j.Status,
                    IsRemote = j.IsRemote,
                    PostedDate = j.PostedDate,
                    AppliedDate = j.AppliedDate,
                    CompanyName = j.CompanyName,
                    CityName = j.CityName,
                    CountryName = j.CountryName,
                    NoteCount = j.NoteCount,
                    Sources = j.Sources
                })
                .ToList();
        }
        catch (Exception ex)
        {
            // The company page must still open if the jobs list fails.
            _logger.LogWarning(ex, "Could not load the jobs of company {Id}.", id);
        }
        ViewBag.Jobs = relatedJobs;

        return View(viewModel);
    }

    //====================== Search API Endpoint ======================

    [HttpGet]
    public async Task<IActionResult> Search(string term = "", CancellationToken ct = default)
    {
        var all = await _companyService.GetAllAsync(ct);

        var filtered = string.IsNullOrWhiteSpace(term)
            ? all
            : all.Where(c =>
                c.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.CityName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                c.CountryName.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var result = filtered.Select(c => new
        {
            c.Id,
            c.Name,
            c.CityName,
            c.CountryName,
            c.Website,
            c.Description,
            c.Address,
            c.AreaName,
            c.Email,
            c.Phone,
            GoogleMapsUrl = !string.IsNullOrEmpty(c.Address)
                ? $"https://www.google.com/maps/search/{Uri.EscapeDataString(c.Address)}"
                : null
        });

        return Json(result);
    }

    // ---------------------------------------------------------------
    // Duplicate check: same name (ignoring case, spaces and punctuation)
    // in the same city. "Emirates NBD" and "emirates-nbd" count as the same.
    private static string Normalize(string? text) =>
        new string((text ?? string.Empty).Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

    private async Task<CompanyDto?> FindDuplicateAsync(
        string name, int cityId, int? excludeId, CancellationToken ct)
    {
        var key = Normalize(name);
        if (key.Length == 0) return null;

        var all = await _companyService.GetAllAsync(ct);
        return all.FirstOrDefault(c =>
            c.Id != (excludeId ?? 0) &&
            c.CityId == cityId &&
            Normalize(c.Name) == key);
    }

    // ---------------------------------------------------------------
    private async Task<SelectList> GetCountriesSelectListAsync(
        CancellationToken ct, int selectedId = 0)
    {
        var countries = await _countryService.GetAllAsync(ct);
        return new SelectList(countries, "Id", "Name", selectedId);
    }

    // Blank text becomes null so an empty box saves as "no value"
    private static string? Clean(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static int? NormalizeArea(int? areaId) => areaId is > 0 ? areaId : null;

    private async Task<SelectList> GetAreasSelectListAsync(
        int cityId, CancellationToken ct, int selectedId = 0)
    {
        var areas = cityId > 0
            ? await _areaService.GetByCityAsync(cityId, ct)
            : new List<Application.DTOs.AreaDto>();

        return new SelectList(areas, "Id", "Name", selectedId);
    }

    private async Task<SelectList> GetCitiesSelectListAsync(
        int countryId, CancellationToken ct, int selectedId = 0)
    {
        var cities = countryId > 0
            ? await _cityService.GetByCountryAsync(countryId, ct)
            : new List<Application.DTOs.CityDto>();

        return new SelectList(cities, "Id", "Name", selectedId);
    }
}