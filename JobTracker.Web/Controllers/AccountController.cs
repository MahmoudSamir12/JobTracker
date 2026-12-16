using JobTracker.Domain.Entities;
using JobTracker.Domain.Interfaces;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobTracker.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<AccountController> _logger;
    private readonly IConfiguration _config;

    public AccountController(
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        ILogger<AccountController> logger,
        IConfiguration config)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _logger = logger;
        _config = config;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        // Already logged in — go straight to dashboard
        if (_signInManager.IsSignedIn(User))
            return RedirectToAction("Index", "Dashboard");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null) await EnsureProfileExistsAsync(user);

            _logger.LogInformation("User logged in: {Email}", model.Email);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        var redirectUrl = Url.Action(nameof(ExternalLoginCallback),
            "Account", new { returnUrl });
        var properties = _signInManager
            .ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return Challenge(properties, provider);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ExternalLoginCallback(
        string? returnUrl = null, string? remoteError = null)
    {
        if (remoteError is not null)
        {
            TempData["Error"] = $"External login error: {remoteError}";
            return RedirectToAction(nameof(Login));
        }

        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info is null)
            return RedirectToAction(nameof(Login));

        // Try to sign in with existing external login
        var result = await _signInManager.ExternalLoginSignInAsync(
            info.LoginProvider, info.ProviderKey,
            isPersistent: true, bypassTwoFactor: true);

        if (result.Succeeded)
        {
            _logger.LogInformation("{Provider} login succeeded.", info.LoginProvider);
            return LocalRedirect(returnUrl ?? "/");
        }

        // If no existing account — create one automatically (single-user app)
        var email = info.Principal.FindFirstValue(
            System.Security.Claims.ClaimTypes.Email);

        if (email is null)
        {
            TempData["Error"] = "Could not retrieve email from external provider.";
            return RedirectToAction(nameof(Login));
        }

        // Only the emails listed in Authentication:AllowedEmails (comma separated) may sign in.
        var allowed = (_config["Authentication:AllowedEmails"] ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (!allowed.Contains(email, StringComparer.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Blocked external sign-in for {Email}.", email);
            TempData["Error"] = "This Google account isn't allowed to sign in.";
            return RedirectToAction(nameof(Login));
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            await _userManager.CreateAsync(user);
        }

        await _userManager.AddLoginAsync(user, info);
        await _signInManager.SignInAsync(user, isPersistent: true);
        await EnsureProfileExistsAsync(user);

        _logger.LogInformation("New user created via {Provider}: {Email}",
            info.LoginProvider, email);

        return LocalRedirect(returnUrl ?? "/");
    }





    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User logged out.");
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied() => View();


    private async Task EnsureProfileExistsAsync(IdentityUser user, CancellationToken ct = default)
    {
        var uow = HttpContext.RequestServices
            .GetRequiredService<IUnitOfWork>();

        // Single-user app — only create a profile if none exists at all
        var all = await uow.UserProfiles.GetAllAsync(ct);
        if (!all.Any())
        {
            var email = user.Email ?? user.UserName ?? "";
            await uow.UserProfiles.AddAsync(new UserProfile
            {
                UserId = user.Id,
                Email = email,
                FullName = email.Split('@')[0]
            }, ct);
            await uow.SaveChangesAsync(ct);
        }
    }


}