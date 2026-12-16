using JobTracker.Domain.Entities;
using JobTracker.Domain.Interfaces;
using JobTracker.Web.Models;
using JobTracker.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<ProfileController> _logger;
        private readonly CvStorage _cv;

        public ProfileController(
            IUnitOfWork uow,
            UserManager<IdentityUser> userManager,
            ILogger<ProfileController> logger,
            CvStorage cv)
        {
            _uow = uow;
            _userManager = userManager;
            _logger = logger;
            _cv = cv;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = await GetOrCreateProfileAsync(user!, ct);

            var viewModel = new UserProfileViewModel
            {
                FullName = profile.FullName,
                Email = profile.Email,
                Phone = profile.Phone,
                JobTitle = profile.JobTitle,
                LinkedInUrl = profile.LinkedInUrl,
                GitHubUrl = profile.GitHubUrl,
                Bio = profile.Bio,
                YearsOfExp = profile.YearsOfExp,
                Skills = profile.Skills,
                Cv = _cv.Find()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Edit(CancellationToken ct)
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = await GetOrCreateProfileAsync(user!, ct);

            var model = new EditUserProfileViewModel
            {
                FullName = profile.FullName,
                Phone = profile.Phone,
                JobTitle = profile.JobTitle,
                LinkedInUrl = profile.LinkedInUrl,
                GitHubUrl = profile.GitHubUrl,
                Bio = profile.Bio,
                YearsOfExp = profile.YearsOfExp,
                Skills = profile.Skills
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            EditUserProfileViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var user = await _userManager.GetUserAsync(User);
                var profile = await GetOrCreateProfileAsync(user!, ct);

                profile.FullName = model.FullName;
                profile.Phone = model.Phone;
                profile.JobTitle = model.JobTitle;
                profile.LinkedInUrl = model.LinkedInUrl;
                profile.GitHubUrl = model.GitHubUrl;
                profile.Bio = model.Bio;
                profile.YearsOfExp = model.YearsOfExp;
                profile.Skills = model.Skills;

                await _uow.UserProfiles.UpdateAsync(profile, ct);
                await _uow.SaveChangesAsync(ct);

                TempData["Success"] = "Profile updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update profile.");
                ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
                return View(model);
            }
        }

        // ── CV (part of the profile) ─────────────────────────────────

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(CvStorage.MaxBytes + 1_048_576)]
        public async Task<IActionResult> UploadCv(IFormFile? cvFile)
        {
            var (ok, error) = await _cv.SaveAsync(cvFile);
            if (ok) TempData["Success"] = "CV uploaded.";
            else TempData["Error"] = error ?? "We couldn't upload the CV. Try again.";
            return RedirectToAction(nameof(Index));
        }

        // Opens a PDF in the browser. Word files can't be previewed, so they download instead.
        [HttpGet]
        public IActionResult ViewCv()
        {
            var cv = _cv.Find();
            if (cv == null) return NotFound();
            if (!cv.CanPreview) return RedirectToAction(nameof(DownloadCv));

            Response.Headers["Content-Disposition"] = "inline; filename=\"CV.pdf\"";
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return PhysicalFile(cv.PhysicalPath, cv.ContentType);
        }

        [HttpGet]
        public IActionResult DownloadCv()
        {
            var cv = _cv.Find();
            if (cv == null) return NotFound();
            return PhysicalFile(cv.PhysicalPath, cv.ContentType, cv.DisplayName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCv()
        {
            if (_cv.Delete()) TempData["Success"] = "CV deleted.";
            else TempData["Error"] = "There is no CV to delete.";
            return RedirectToAction(nameof(Index));
        }

        // ── Helpers ──────────────────────────────────────────────────

        private async Task<UserProfile> GetOrCreateProfileAsync(IdentityUser user, CancellationToken ct)
        {
            // Single-user app — there is only ONE profile in the database
            var all = await _uow.UserProfiles.GetAllAsync(ct);

            if (all.Any())
                return all.First();

            var email = user.Email ?? user.UserName ?? "";
            var newProfile = new UserProfile
            {
                UserId = user.Id,
                Email = email,
                FullName = email.Split('@')[0]
            };

            await _uow.UserProfiles.AddAsync(newProfile, ct);
            await _uow.SaveChangesAsync(ct);

            return newProfile;
        }
    }
}