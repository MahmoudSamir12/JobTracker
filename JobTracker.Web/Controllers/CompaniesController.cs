using JobTracker.Application.DTOs.Company;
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
    private readonly ILogger<CompaniesController> _logger;

    public CompaniesController(
        ICompanyService companyService,
        ICountryService countryService,
        ICityService cityService,
        ILogger<CompaniesController> logger)
    {
        _companyService = companyService;
        _countryService = countryService;
        _cityService = cityService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string search = "", int page = 1, CancellationToken ct = default)
    {
        const int pageSize = 10;

        var result = await _companyService.GetPagedAsync(page, pageSize, search, ct);

        var viewModel = new PagedViewModel<CompanyViewModel>
        {
            Items = result.Items.Select(c => new CompanyViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Website = c.Website,
                Description = c.Description,
                CityName = c.CityName,
                CountryName = c.CountryName,
                Address = c.Address
            }).ToList(),
            Pagination = PaginationViewModel.Create(result.TotalCount, page, pageSize)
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
                Address = model.Address
            };

            await _companyService.CreateAsync(dto, ct);
            TempData["Success"] = $"Company '{model.Name}' added successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create company.");
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            model.Countries = await GetCountriesSelectListAsync(ct);
            model.Cities = await GetCitiesSelectListAsync(model.CountryId, ct);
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
            CityId = company.CityId,
            CountryId = city.CountryId,  // ← this was 0 before
            Countries = await GetCountriesSelectListAsync(ct, city.CountryId),
            Cities = await GetCitiesSelectListAsync(city.CountryId, ct, company.CityId)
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
                CityId = model.CityId
            };

            await _companyService.UpdateAsync(dto, ct);
            TempData["Success"] = $"Company '{model.Name}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update company {Id}.", model.Id);
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            model.Countries = await GetCountriesSelectListAsync(ct, model.CountryId);
            model.Cities = await GetCitiesSelectListAsync(model.CountryId, ct, model.CityId);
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

        var viewModel = new CompanyViewModel
        {
            Id = company.Id,
            Name = company.Name,
            Website = company.Website,
            Description = company.Description,
            CityName = company.CityName,
            CountryName = company.CountryName,
            Address = company.Address
        };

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
            GoogleMapsUrl = !string.IsNullOrEmpty(c.Address)
                ? $"https://www.google.com/maps/search/{Uri.EscapeDataString(c.Address)}"
                : null
        });

        return Json(result);
    }

    // ---------------------------------------------------------------
    private async Task<SelectList> GetCountriesSelectListAsync(
        CancellationToken ct, int selectedId = 0)
    {
        var countries = await _countryService.GetAllAsync(ct);
        return new SelectList(countries, "Id", "Name", selectedId);
    }

    private async Task<SelectList> GetCitiesSelectListAsync(
        int countryId, CancellationToken ct, int selectedId = 0)
    {
        var cities = countryId > 0
            ? await _cityService.GetByCountryAsync(countryId, ct)
            : new List<Application.DTOs.City.CityDto>();

        return new SelectList(cities, "Id", "Name", selectedId);
    }
}