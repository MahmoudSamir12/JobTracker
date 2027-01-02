using Azure.Core;
using JobTracker.Application.DTOs;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Enums;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Controllers;

[Authorize]
public class JobAdvertisementsController : Controller
{
    private readonly IJobAdvertisementService _jobService;
    private readonly IJobNoteService _noteService;
    private readonly ICompanyService _companyService;
    private readonly ICountryService _countryService;
    private readonly ICityService _cityService;
    private readonly IAreaService _areaService;
    private readonly IJobSourceService _jobSourceService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<JobAdvertisementsController> _logger;

    public JobAdvertisementsController(
        IJobAdvertisementService jobService,
        IJobNoteService noteService,
        ICompanyService companyService,
        ICountryService countryService,
        ICityService cityService,
        IAreaService areaService,
        IJobSourceService jobSourceService,
        IConfiguration configuration,
        ILogger<JobAdvertisementsController> logger)
    {
        _jobService = jobService;
        _noteService = noteService;
        _companyService = companyService;
        _countryService = countryService;
        _cityService = cityService;
        _areaService = areaService;
        _jobSourceService = jobSourceService;
        _configuration = configuration;
        _logger = logger;
    }

    // GET: /JobAdvertisements?status=Applied&search=developer&countryId=1&cityId=2&areaId=3&page=2
    public async Task<IActionResult> Index(
        ApplicationStatus? status, string? search,
        int countryId = 0, int cityId = 0, int areaId = 0,
        int page = 1, CancellationToken ct = default)
    {
        const int pageSize = 10;
        page = Math.Max(1, page);
        search = search?.Trim();

        // An area belongs to one city, and a city to one country, so a lower
        // filter is dropped when the one above it is not chosen.
        if (countryId <= 0) { cityId = 0; }
        if (cityId <= 0) { areaId = 0; }

        PagedViewModel<JobAdvertisementViewModel> viewModel;
        var hasLocation = countryId > 0 || cityId > 0 || areaId > 0;

        if (string.IsNullOrEmpty(search) && !hasLocation)
        {
            var result = await _jobService.GetPagedAsync(page, pageSize, status, ct);

            viewModel = new PagedViewModel<JobAdvertisementViewModel>
            {
                Items = result.Items.Select(MapToViewModel).ToList(),
                Pagination = PaginationViewModel.Create(result.TotalCount, page, pageSize)
            };
        }
        else
        {
            // Search and location filters work across ALL pages:
            // load the matching-status jobs, filter, then page the result.
            var all = await _jobService.GetPagedAsync(1, 1000, status, ct);
            IEnumerable<JobAdvertisementDto> filtered = all.Items;

            if (countryId > 0)
            {
                var cityIds = (await _cityService.GetByCountryAsync(countryId, ct))
                    .Select(c => c.Id).ToHashSet();
                filtered = filtered.Where(j => cityIds.Contains(j.CityId));
            }

            if (cityId > 0)
                filtered = filtered.Where(j => j.CityId == cityId);

            if (areaId > 0)
            {
                // A job's area is the area of its company
                var companies = (await _companyService.GetAllAsync(ct)).ToDictionary(c => c.Id);
                filtered = filtered.Where(j =>
                    companies.TryGetValue(j.CompanyId, out var c) && c.AreaId == areaId);
            }

            if (!string.IsNullOrEmpty(search))
            {
                bool Has(string? text) =>
                    !string.IsNullOrEmpty(text) &&
                    text.Contains(search, StringComparison.OrdinalIgnoreCase);

                filtered = filtered.Where(j => Has(j.Title) || Has(j.CompanyName) || Has(j.CityName) || Has(j.CountryName)
                                || Has(j.SalaryRange) || j.Sources.Any(s => Has(s.SourceName)));
            }

            var list = filtered.ToList();
            var lastPage = Math.Max(1, (int)Math.Ceiling(list.Count / (double)pageSize));
            page = Math.Min(page, lastPage);

            viewModel = new PagedViewModel<JobAdvertisementViewModel>
            {
                Items = list.Skip((page - 1) * pageSize).Take(pageSize).Select(MapToViewModel).ToList(),
                Pagination = PaginationViewModel.Create(list.Count, page, pageSize)
            };
        }

        // Dropdowns for the Country > City > Area filter
        var countries = await _countryService.GetAllAsync(ct);
        ViewBag.Countries = new SelectList(countries, "Id", "Name", countryId);

        var cities = countryId > 0
            ? await _cityService.GetByCountryAsync(countryId, ct)
            : new List<Application.DTOs.CityDto>();
        ViewBag.Cities = new SelectList(cities, "Id", "Name", cityId);

        var areas = cityId > 0
            ? await _areaService.GetByCityAsync(cityId, ct)
            : new List<Application.DTOs.AreaDto>();
        ViewBag.Areas = new SelectList(areas, "Id", "Name", areaId);

        ViewBag.CountryId = countryId;
        ViewBag.CityId = cityId;
        ViewBag.AreaId = areaId;
        ViewBag.CurrentStatus = status;
        ViewBag.Search = search;
        ViewBag.Statuses = Enum.GetValues<ApplicationStatus>();

        return View(viewModel);
    }

    //JobAdvertisement Analysis
    public async Task<IActionResult> Analyze(int? id, CancellationToken ct)
    {
        if (id.HasValue)
        {
            try
            {
                var job = await _jobService.GetByIdAsync(id.Value, ct);
                ViewBag.JobTitle = job.Title;
                ViewBag.JobDescription = job.Description ?? string.Empty;
                ViewBag.JobId = job.Id;
            }
            catch
            {
                ViewBag.JobTitle = string.Empty;
                ViewBag.JobDescription = string.Empty;
                ViewBag.JobId = null;
            }
        }
        else
        {
            ViewBag.JobTitle = string.Empty;
            ViewBag.JobDescription = string.Empty;
            ViewBag.JobId = null;
        }

        return View();
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> AnalyzeJob(
    [FromBody] AnalyzeJobRequest request,
    CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
            return BadRequest(new { error = "Job description is required." });

        try
        {
            var apiKey = (_configuration["Gemini:ApiKey"] ?? "").Trim().Trim('"', '\'');
            if (string.IsNullOrWhiteSpace(apiKey) ||
                apiKey.Equals("PLACEHOLDER", StringComparison.OrdinalIgnoreCase))
                return StatusCode(500, new { error = "Gemini API key is not configured on this server." });

            // Never log the key itself. Both old (AIza...) and new (AQ....) keys are accepted.
            _logger.LogInformation("Gemini key loaded, length {Length}.", apiKey.Length);

            var client = HttpContext.RequestServices
                .GetRequiredService<IHttpClientFactory>()
                .CreateClient("Gemini");

            var prompt =
                "You are an expert technical interviewer for .NET software development. " +
                "Analyze the job posting below and return ONLY a valid JSON object. " +
                "No markdown, no explanation, no text before or after the JSON.\n\n" +
                $"Job Title: {request.Title ?? "Software Developer"}\n" +
                $"Job Description:\n{request.Description}\n\n" +
                "Return exactly this JSON structure:\n" +
                "{\n" +
                "  \"summary\": \"2-3 sentence summary of the role\",\n" +
                "  \"skills\": [\"skill1\", \"skill2\", \"skill3\"],\n" +
                "  \"questions\": [\n" +
                "    {\n" +
                "      \"question\": \"Interview question?\",\n" +
                "      \"answer\": \"Concise answer\",\n" +
                "      \"category\": \"Technical\",\n" +
                "      \"difficulty\": \"Medium\"\n" +
                "    }\n" +
                "  ]\n" +
                "}\n\n" +
                "Rules:\n" +
                "- Generate exactly 12 questions\n" +
                "- category must be one of: Technical, Behavioral, Situational\n" +
                "- difficulty must be one of: Easy, Medium, Hard\n" +
                "- Return ONLY the JSON object, nothing else";

            // Gemini request body
            var promptEncoded = System.Text.Json.JsonSerializer.Serialize(prompt);
            var bodyJson =
                "{" +
                "\"contents\":[{" +
                "\"parts\":[{\"text\":" + promptEncoded + "}]" +
                "}]," +
                "\"generationConfig\":{" +
                "\"temperature\":0.3," +
                "\"maxOutputTokens\":2000" +
                "}" +
                "}";

            _logger.LogInformation("Sending request to Gemini API...");

            // NEW — current stable model (free tier, fast, capable)
            var endpoint =
                "v1beta/models/gemini-2.5-flash-lite:generateContent";

            var httpContent = new StringContent(
                bodyJson,
                System.Text.Encoding.UTF8,
                "application/json");

            // The key goes in a header, as Google documents, not in the URL.
            using var geminiRequest = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = httpContent };
            geminiRequest.Headers.Add("x-goog-api-key", apiKey);

            var response = await client.SendAsync(geminiRequest, ct);
            var rawBody = await response.Content.ReadAsStringAsync(ct);

            _logger.LogInformation(
                "Gemini response {Status}: {Preview}",
                (int)response.StatusCode,
                rawBody[..Math.Min(500, rawBody.Length)]);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Gemini error {Status}: {Body}",
                    (int)response.StatusCode, rawBody);
                return StatusCode((int)response.StatusCode,
                    new { error = $"Gemini API error {(int)response.StatusCode}: {rawBody}" });
            }

            using var doc = System.Text.Json.JsonDocument.Parse(rawBody);
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";

            var clean = System.Text.RegularExpressions.Regex
                .Replace(text, @"```json\s*|```\s*", "").Trim();

            using var __ = System.Text.Json.JsonDocument.Parse(clean);
            return Content(clean, "application/json");
        }
        catch (System.Text.Json.JsonException jex)
        {
            _logger.LogError(jex, "Gemini returned unparseable JSON.");
            return StatusCode(500, new { error = "AI returned invalid format. Please try again." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AnalyzeJob failed: {Message}", ex.Message);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    public async Task<IActionResult> TestApi(CancellationToken ct)
    {
        try
        {
            var apiKey = _configuration["Gemini:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                return Content("ERROR: Gemini:ApiKey is missing from appsettings.json",
                    "text/plain");

            IHttpClientFactory? factory = null;
            try
            {
                factory = HttpContext.RequestServices
                    .GetRequiredService<IHttpClientFactory>();
            }
            catch (Exception ex)
            {
                return Content(
                    $"ERROR: IHttpClientFactory not registered.\n{ex.Message}",
                    "text/plain");
            }

            var client = factory.CreateClient("Gemini");

            var bodyJson =
                "{\"contents\":[{\"parts\":[{\"text\":\"Say hello in one word.\"}]}]}";

            var httpContent = new StringContent(
                bodyJson, System.Text.Encoding.UTF8, "application/json");

            using var testRequest = new HttpRequestMessage(
                HttpMethod.Post, "v1beta/models/gemini-2.5-flash-lite:generateContent")
            { Content = httpContent };
            testRequest.Headers.Add("x-goog-api-key", apiKey.Trim());
            var response = await client.SendAsync(testRequest, ct);

            var body = await response.Content.ReadAsStringAsync(ct);

            var parts2 = System.Text.Json.JsonDocument.Parse(body)
                                                        .RootElement
                                                        .GetProperty("candidates")[0]
                                                        .GetProperty("content")
                                                        .GetProperty("parts");

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Status: {(int)response.StatusCode}");
            sb.AppendLine($"Parts count: {parts2.GetArrayLength()}");
            int i = 0;
            foreach (var p in parts2.EnumerateArray())
            {
                sb.AppendLine($"\n--- Part {i++} ---");
                sb.AppendLine(p.ToString()[..Math.Min(200, p.ToString().Length)]);
            }
            return Content(sb.ToString(), "text/plain");
        }
        catch (Exception ex)
        {
            return Content(
                $"EXCEPTION: {ex.GetType().Name}\n\n" +
                $"MESSAGE: {ex.Message}\n\n" +
                $"STACK:\n{ex.StackTrace}",
                "text/plain");
        }
    }


    public record AnalyzeJobRequest(string? Title, string Description);

    //======================================================


    // GET: /JobAdvertisements/Details/5
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var job = await _jobService.GetByIdAsync(id, ct);
        var notes = await _noteService.GetByJobAsync(id, ct);

        var viewModel = new JobDetailViewModel
        {
            Job = MapToViewModel(job),
            Notes = notes.ToList()
        };

        return View(viewModel);
    }

    // GET: /JobAdvertisements/GetCompanyLocation?id=5
    // Used by the Add/Edit job forms to fill in country and city from the chosen company.
    [HttpGet]
    public async Task<IActionResult> GetCompanyLocation(int id, CancellationToken ct)
    {
        try
        {
            var company = await _companyService.GetByIdAsync(id, ct);
            var city = await _cityService.GetByIdAsync(company.CityId, ct);
            return Json(new { countryId = city.CountryId, cityId = company.CityId });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not find the location of company {Id}.", id);
            return NotFound();
        }
    }

    // GET: /JobAdvertisements/Create
    public async Task<IActionResult> Create(int? companyId, CancellationToken ct)
    {
        var model = new CreateJobAdvertisementViewModel
        {
            // Opened from a company page ("Add job for this company")
            CompanyId = companyId ?? 0
        };
        await PopulateDropdownsAsync(model, ct);
        return View(model);
    }

    // POST: /JobAdvertisements/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateJobAdvertisementViewModel model, CancellationToken ct)
    {
        // Remove empty source rows submitted from the dynamic form
        model.Sources = model.Sources
            .Where(s => s.JobSourceId > 0 && !string.IsNullOrWhiteSpace(s.Url))
            .ToList();

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model, ct);
            return View(model);
        }

        model.Title = model.Title.Trim();

        var duplicate = await FindDuplicateJobAsync(model.Title, model.CompanyId, model.Sources, 0, ct);
        if (duplicate != null)
        {
            ModelState.AddModelError(string.Empty, duplicate.Value.Message);
            ViewBag.ExistingJobId = duplicate.Value.Id;
            await PopulateDropdownsAsync(model, ct);
            return View(model);
        }

        try
        {
            var dto = new CreateJobAdvertisementDto
            {
                Title = model.Title,
                Description = model.Description,
                SalaryRange = model.SalaryRange,
                Status = model.Status,
                IsRemote = model.IsRemote,
                PostedDate = model.PostedDate,
                CompanyId = model.CompanyId,
                CityId = model.CityId,
                Sources = model.Sources
            };

            var created = await _jobService.CreateAsync(dto, ct);
            TempData["Success"] = $"Job '{model.Title}' added successfully.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create job advertisement.");
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            await PopulateDropdownsAsync(model, ct);
            return View(model);
        }
    }

    // GET: /JobAdvertisements/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var job = await _jobService.GetByIdAsync(id, ct);

        // Get the city to find which country to pre-select
        var city = await _cityService.GetByIdAsync(job.CityId, ct);

        var model = new EditJobAdvertisementViewModel
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            SalaryRange = job.SalaryRange,
            Status = job.Status,
            IsRemote = job.IsRemote,
            PostedDate = job.PostedDate,
            AppliedDate = job.AppliedDate,
            CompanyId = job.CompanyId,
            CityId = job.CityId,
            CountryId = city.CountryId,
            // Map existing sources so they appear in the form
            Sources = job.Sources
                .Select(s => new JobAdSourceInputDto
                {
                    JobSourceId = s.JobSourceId,
                    Url = s.Url
                }).ToList()
        };

        await PopulateDropdownsAsync(model, ct);
        return View(model);
    }

    // POST: /JobAdvertisements/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditJobAdvertisementViewModel model, CancellationToken ct)
    {
        model.Sources = model.Sources
            .Where(s => s.JobSourceId > 0 && !string.IsNullOrWhiteSpace(s.Url))
            .ToList();

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model, ct);
            return View(model);
        }

        model.Title = model.Title.Trim();

        var duplicate = await FindDuplicateJobAsync(model.Title, model.CompanyId, model.Sources, model.Id, ct);
        if (duplicate != null)
        {
            ModelState.AddModelError(string.Empty, duplicate.Value.Message);
            ViewBag.ExistingJobId = duplicate.Value.Id;
            await PopulateDropdownsAsync(model, ct);
            return View(model);
        }

        try
        {
            var dto = new UpdateJobAdvertisementDto
            {
                Id = model.Id,
                Title = model.Title,
                Description = model.Description,
                SalaryRange = model.SalaryRange,
                Status = model.Status,
                IsRemote = model.IsRemote,
                PostedDate = model.PostedDate,
                AppliedDate = model.AppliedDate,
                CompanyId = model.CompanyId,
                CityId = model.CityId,
                Sources = model.Sources
            };

            await _jobService.UpdateAsync(dto, ct);
            TempData["Success"] = "Job updated successfully.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update job {Id}.", model.Id);
            ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
            await PopulateDropdownsAsync(model, ct);
            return View(model);
        }
    }

    // POST: /JobAdvertisements/UpdateStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        int id, ApplicationStatus status, CancellationToken ct)
    {
        try
        {
            await _jobService.UpdateStatusAsync(id, status, ct);
            TempData["Success"] = $"Status updated to {status}.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update status for job {Id}.", id);
            TempData["Error"] = "Failed to update status.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // POST: /JobAdvertisements/AddNote
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(
        int jobId, string content, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(content))
        {
            await _noteService.CreateAsync(new CreateJobNoteDto
            {
                JobAdvertisementId = jobId,
                Content = content.Trim()
            }, ct);

            TempData["Success"] = "Note added.";
        }

        return RedirectToAction(nameof(Details), new { id = jobId });
    }

    // POST: /JobAdvertisements/DeleteNote
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNote(
        int noteId, int jobId, CancellationToken ct)
    {
        await _noteService.DeleteAsync(noteId, ct);
        TempData["Success"] = "Note deleted.";
        return RedirectToAction(nameof(Details), new { id = jobId });
    }

    // POST: /JobAdvertisements/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            await _jobService.DeleteAsync(id, ct);
            TempData["Success"] = "Job deleted.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete job {Id}.", id);
            TempData["Error"] = "Failed to delete.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // ---------------------------------------------------------------
    // Duplicate check for jobs. A job is a duplicate when:
    //  1. one of its post links is already saved on another job, or
    //  2. another job at the same company has the same title.
    private static string NormalizeText(string? text) =>
        new string((text ?? string.Empty).Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

    private static readonly HashSet<string> TrackingParams = new(StringComparer.OrdinalIgnoreCase)
    {
        "trk", "trackingId", "refId", "ref", "fbclid", "gclid", "origin", "from", "src", "source"
    };

    // Makes two links to the same post compare equal: ignores http/https,
    // "www.", a trailing slash, #fragments and tracking parameters.
    private static string NormalizeUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return string.Empty;
        var text = url.Trim();

        if (!Uri.TryCreate(text, UriKind.Absolute, out var uri))
            return text.ToLowerInvariant().TrimEnd('/');

        var host = uri.Host.ToLowerInvariant();
        if (host.StartsWith("www.")) host = host[4..];

        var kept = uri.Query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Where(part =>
            {
                var key = part.Split('=')[0];
                return !key.StartsWith("utm_", StringComparison.OrdinalIgnoreCase)
                       && !TrackingParams.Contains(key);
            })
            .OrderBy(part => part, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var result = host + uri.AbsolutePath.TrimEnd('/');
        if (kept.Count > 0) result += "?" + string.Join("&", kept);
        return result.ToLowerInvariant();
    }

    private async Task<(int Id, string Message)?> FindDuplicateJobAsync(
        string title, int companyId, IEnumerable<JobAdSourceInputDto> sources,
        int excludeId, CancellationToken ct)
    {
        var urls = sources
            .Select(s => NormalizeUrl(s.Url))
            .Where(u => u.Length > 0)
            .ToHashSet();
        var titleKey = NormalizeText(title);

        var all = await _jobService.GetPagedAsync(1, 1000, null, ct);

        foreach (var job in all.Items.Where(j => j.Id != excludeId))
        {
            if (job.Sources.Any(s => urls.Contains(NormalizeUrl(s.Url))))
                return (job.Id,
                    $"This job post link is already saved on \"{job.Title}\" ({job.CompanyName}).");

            if (job.CompanyId == companyId && titleKey.Length > 0 && NormalizeText(job.Title) == titleKey)
                return (job.Id,
                    $"You already have a job called \"{job.Title}\" at {job.CompanyName}.");
        }

        return null;
    }

    private static JobAdvertisementViewModel MapToViewModel(
        JobAdvertisementDto dto) => new()
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            SalaryRange = dto.SalaryRange,
            Status = dto.Status,
            IsRemote = dto.IsRemote,
            PostedDate = dto.PostedDate,
            AppliedDate = dto.AppliedDate,
            CompanyName = dto.CompanyName,
            CityName = dto.CityName,
            CountryName = dto.CountryName,
            NoteCount = dto.NoteCount,
            Sources = dto.Sources
        };

    private async Task PopulateDropdownsAsync(
    CreateJobAdvertisementViewModel model, CancellationToken ct)
    {
        var companies = await _companyService.GetAllAsync(ct);
        var countries = await _countryService.GetAllAsync(ct);
        var jobSources = await _jobSourceService.GetAllAsync(ct);

        model.Companies = new SelectList(
            companies.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = c.Id == model.CompanyId
            }),
            "Value", "Text");

        model.Countries = new SelectList(
            countries.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.FlagEmoji} {c.Name}",
                Selected = c.Id == model.CountryId
            }),
            "Value", "Text");

        model.JobSources = new SelectList(
            jobSources.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            }),
            "Value", "Text");

        model.Statuses = new SelectList(
            Enum.GetValues<ApplicationStatus>()
                .Select(s => new SelectListItem
                {
                    Value = ((int)s).ToString(),
                    Text = s.ToString(),
                    Selected = s == model.Status
                }),
            "Value", "Text");

        if (model.CountryId > 0)
        {
            var cities = await _cityService.GetByCountryAsync(model.CountryId, ct);
            model.Cities = new SelectList(
                cities.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = c.Id == model.CityId
                }),
                "Value", "Text");
        }
        else
        {
            model.Cities = new SelectList(
                Enumerable.Empty<SelectListItem>(), "Value", "Text");
        }
    }

    private async Task PopulateDropdownsAsync(
        EditJobAdvertisementViewModel model, CancellationToken ct)
    {
        var companies = await _companyService.GetAllAsync(ct);
        var countries = await _countryService.GetAllAsync(ct);
        var jobSources = await _jobSourceService.GetAllAsync(ct);

        model.Companies = new SelectList(
            companies.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = c.Id == model.CompanyId
            }),
            "Value", "Text");

        model.Countries = new SelectList(
            countries.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.FlagEmoji} {c.Name}",
                Selected = c.Id == model.CountryId
            }),
            "Value", "Text");

        model.JobSources = new SelectList(
            jobSources.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            }),
            "Value", "Text");

        model.Statuses = new SelectList(
            Enum.GetValues<ApplicationStatus>()
                .Select(s => new SelectListItem
                {
                    Value = ((int)s).ToString(),
                    Text = s.ToString(),
                    Selected = s == model.Status
                }),
            "Value", "Text");

        if (model.CountryId > 0)
        {
            var cities = await _cityService.GetByCountryAsync(model.CountryId, ct);
            model.Cities = new SelectList(
                cities.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = c.Id == model.CityId
                }),
                "Value", "Text");
        }
        else
        {
            model.Cities = new SelectList(
                Enumerable.Empty<SelectListItem>(), "Value", "Text");
        }
    }
}