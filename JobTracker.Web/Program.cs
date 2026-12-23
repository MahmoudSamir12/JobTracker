using JobTracker.Application.DependencyInjection;
using JobTracker.Infrastructure.DependencyInjection;
using JobTracker.Infrastructure.Persistence;
using JobTracker.Infrastructure.Persistence.Seed;
using JobTracker.Web.DependencyInjection;
using JobTracker.Web.Middleware;
using JobTracker.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services));

    builder.Services.AddControllersWithViews();
    builder.Services.AddApplicationServices();
    builder.Services.AddInfrastructureServices(builder.Configuration);

    // HttpClient INSIDE the try block
    builder.Services.AddHttpClient("Groq", client =>
    {
        client.BaseAddress = new Uri("https://api.groq.com/");
        client.Timeout = TimeSpan.FromSeconds(60);
    });

    // Google sign-in is optional: it is only registered when real credentials exist.
    var googleId = builder.Configuration["Authentication:Google:ClientId"];
    var googleSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    if (!string.IsNullOrWhiteSpace(googleId) && googleId != "PLACEHOLDER" &&
        !string.IsNullOrWhiteSpace(googleSecret) && googleSecret != "PLACEHOLDER")
    {
        builder.Services.AddAuthentication()
            .AddGoogle(options =>
            {
                options.ClientId = googleId;
                options.ClientSecret = googleSecret;
                options.CallbackPath = "/signin-google";
            });
    }

    builder.Services.AddWebServices();
    builder.Services.AddSingleton<CvStorage>();

    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

    builder.Services.AddResponseCompression(options =>
    {
        options.EnableForHttps = true;
    });

    builder.Services.AddHealthChecks()
        .AddDbContextCheck<AppDbContext>();

    builder.Services.AddAntiforgery(options =>
    {
        options.HeaderName = "RequestVerificationToken";
    });

    //Make http:// forward to https://.
    //AddHttpsRedirection(... HttpsPort = 443) tells it which port to send people to.
    //Behind IIS on Somee, the app can't always work that out, so the redirect may do nothing.
    builder.Services.AddHttpsRedirection(options => options.HttpsPort = 443);

    //Gemini API client for Google Generative AI
    builder.Services.AddHttpClient("Gemini", client =>
    {
        client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
        client.Timeout = TimeSpan.FromSeconds(60);
    });

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        await db.Database.MigrateAsync();
        await InterviewQuestionSeed.SeedAsync(db);

        var adminEmail = config["AdminUser:Email"]!;
        var adminPassword = config["AdminUser:Password"]!;

        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
                Log.Information("Admin user seeded: {Email}", adminEmail);
            else
                Log.Warning("Admin seed failed: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    if (!app.Environment.IsDevelopment())
        app.UseHsts();

    // Compression must wrap everything, including the exception middleware,
    // otherwise an error page can be sent with a stale Content-Encoding header.
    app.UseResponseCompression();
    app.UseMiddleware<GlobalExceptionMiddleware>();
    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseSerilogRequestLogging();
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Dashboard}/{action=Index}/{id?}");

    app.MapHealthChecks("/health");

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start.");
}
finally
{
    Log.CloseAndFlush();
}