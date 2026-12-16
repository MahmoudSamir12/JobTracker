using Azure.Core;
using JobTracker.Application.DTOs.JobAdvertisement;
using JobTracker.Application.DTOs.JobNote;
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
    private readonly IJobSourceService _jobSourceService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<JobAdvertisementsController> _logger;

    public JobAdvertisementsController(
        IJobAdvertisementService jobService,
        IJobNoteService noteService,
        ICompanyService companyService,
        ICountryService countryService,
        ICityService cityService,
        IJobSourceService jobSourceService,
        IConfiguration configuration,
        ILogger<JobAdvertisementsController> logger)
    {
        _jobService = jobService;
        _noteService = noteService;
        _companyService = companyService;
        _countryService = countryService;
        _cityService = cityService;
        _jobSourceService = jobSourceService;
        _configuration = configuration;
        _logger = logger;
    }

    // GET: /JobAdvertisements
    public async Task<IActionResult> Index(
    ApplicationStatus? status, int page = 1, CancellationToken ct = default)
    {
        const int pageSize = 10;

        var result = await _jobService.GetPagedAsync(page, pageSize, status, ct);

        var viewModel = new PagedViewModel<JobAdvertisementViewModel>
        {
            Items = result.Items.Select(MapToViewModel).ToList(),
            Pagination = PaginationViewModel.Create(result.TotalCount, page, pageSize)
        };

        ViewBag.CurrentStatus = status;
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
            var apiKey = _configuration["Groq:ApiKey"] ?? "";
            if (string.IsNullOrWhiteSpace(apiKey))
                return StatusCode(500, new { error = "Groq API key is not configured." });

            var client = HttpContext.RequestServices
                .GetRequiredService<IHttpClientFactory>()
                .CreateClient("Groq");

            var prompt =
                "You are an expert technical interviewer for .NET software development. " +
                "Analyze the job posting below. " +
                "Return ONLY a valid JSON object — no markdown, no explanation.\n\n" +
                $"Job Title: {request.Title ?? "Software Developer"}\n" +
                $"Job Description:\n{request.Description}\n\n" +
                "Return exactly this JSON:\n" +
                "{\"summary\":\"2-3 sentence summary\"," +
                "\"skills\":[\"skill1\",\"skill2\"]," +
                "\"questions\":[{\"question\":\"Q?\",\"answer\":\"A\"," +
                "\"category\":\"Technical\",\"difficulty\":\"Medium\"}]}\n\n" +
                "Generate exactly 12 questions. " +
                "category: Technical|Behavioral|Situational. " +
                "difficulty: Easy|Medium|Hard. " +
                "Return ONLY JSON, nothing else.";

            var promptEncoded = System.Text.Json.JsonSerializer.Serialize(prompt);

            // Groq uses OpenAI-compatible API format
            var bodyJson =
                "{" +
                "\"model\":\"llama-3.3-70b-versatile\"," +
                "\"messages\":[{\"role\":\"user\",\"content\":" + promptEncoded + "}]," +
                "\"temperature\":0.3," +
                "\"max_tokens\":2000" +
                "}";

            var httpContent = new StringContent(
                bodyJson, System.Text.Encoding.UTF8, "application/json");

            // Groq uses Bearer token auth
            var httpRequest = new HttpRequestMessage(
                HttpMethod.Post, "openai/v1/chat/completions")
            {
                Content = httpContent
            };
            httpRequest.Headers.Add("Authorization", $"Bearer {apiKey.Trim()}");

            _logger.LogInformation("Sending request to Groq API...");

            var response = await client.SendAsync(httpRequest, ct);
            var rawBody = await response.Content.ReadAsStringAsync(ct);

            _logger.LogInformation("Groq response {Status}: {Preview}",
                (int)response.StatusCode,
                rawBody[..Math.Min(300, rawBody.Length)]);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode,
                    new { error = $"Groq API error {(int)response.StatusCode}: {rawBody}" });

            // Groq/OpenAI response format
            using var doc = System.Text.Json.JsonDocument.Parse(rawBody);
            var text = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            var clean = System.Text.RegularExpressions.Regex
                .Replace(text, @"```json\s*|```\s*", "").Trim();

            using var __ = System.Text.Json.JsonDocument.Parse(clean);
            return Content(clean, "application/json");
        }
        catch (System.Text.Json.JsonException jex)
        {
            _logger.LogError(jex, "Groq returned unparseable JSON.");
            return StatusCode(500, new { error = "AI returned invalid format. Try again." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AnalyzeJob failed: {Message}", ex.Message);
            return StatusCode(500, new { error = ex.Message });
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

    // GET: /JobAdvertisements/Create
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var model = new CreateJobAdvertisementViewModel();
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