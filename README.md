# JobTracker

A web application for managing your job search in one place. Track job applications, companies, locations and interview questions, and keep your profile and CV together. It works well on phones and desktops.

**Live demo:** https://mahmoudjobtracker.somee.com

Built with ASP.NET Core MVC 8 and Clean Architecture.


## Features

- **Dashboard** with totals, an application pipeline (Seen, Applied, Interview, Offer, Rejected) and a status overview.
- **Job advertisements**: title, company, location, salary range, remote flag, posted and applied dates, status, notes, and one or more source links per job (LinkedIn, company site, and so on). Search and filter by status.
- **Companies** with website, description, address and a Google Maps link.
- **Locations**: manage countries and cities, with a country-to-city dropdown on the company and job forms.
- **Job sources**: the sites you search on.
- **Interview questions**: built-in and custom questions with category, difficulty and a show/hide answer, plus text-to-speech and a translate shortcut.
- **Profile**: personal details, links, skills and an about section, with a profile-strength meter.
- **CV**: upload, view in the browser (PDF), download, replace and delete. PDF, DOC and DOCX up to 5 MB, with file-signature validation. Files are stored privately and only served to the signed-in user.
- **Authentication**: ASP.NET Core Identity with email and password, plus Google sign-in limited to allowed email addresses.
- **Mobile-first UI**: responsive layout with a bottom navigation bar on phones, a sidebar on desktop, and accessible forms and dialogs.

## Tech stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 8), Razor views |
| Architecture | Clean Architecture: Domain, Application, Infrastructure, Web |
| Data | Entity Framework Core, SQL Server, repository and unit-of-work pattern |
| Auth | ASP.NET Core Identity, Google OAuth |
| Validation and mapping | FluentValidation, AutoMapper |
| Logging | Serilog (console and rolling file) |
| Other | Response compression, security-headers middleware, global exception middleware, health check at `/health` |
| Front end | Custom CSS design system, Bootstrap Icons, SweetAlert2 |
| Hosting | Somee (IIS), deployed with Visual Studio Publish |

## Project structure

```
JobTracker.sln
JobTracker.Domain/          Entities, enums, repository interfaces
JobTracker.Application/     DTOs, service interfaces, validators, mappings, exceptions
JobTracker.Infrastructure/  EF Core DbContext, migrations, repositories, services
JobTracker.Web/             Controllers, view models, Razor views, middleware, wwwroot
```

## Run it locally

**Requirements:** .NET 8 SDK and SQL Server (SQL Server Express is fine).

1. Clone the repository:
   ```
   git clone https://github.com/YOUR-USERNAME/JobTracker.git
   cd JobTracker/JobTracker.Web
   ```
2. Store your settings with User Secrets so they never enter the repository:
   ```
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=JobTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   dotnet user-secrets set "AdminUser:Email" "admin@jobtracker.com"
   dotnet user-secrets set "AdminUser:Password" "choose-a-strong-password"
   ```
3. Optional settings:
   ```
   dotnet user-secrets set "Groq:ApiKey" "your-key"
   dotnet user-secrets set "Authentication:Google:ClientId" "your-client-id"
   dotnet user-secrets set "Authentication:Google:ClientSecret" "your-client-secret"
   dotnet user-secrets set "Authentication:AllowedEmails" "you@example.com"
   ```
   For Google sign-in, create an OAuth client in Google Cloud Console and add `https://localhost:7058/signin-google` as a redirect URI (use your own port). Google sign-in is skipped when no credentials are set.
4. Run the app:
   ```
   dotnet run
   ```
   The database is created and migrated on first start, and the built-in interview questions and the admin user are seeded.
5. Sign in with the admin email and password you set.

## Security notes

- No secrets are stored in the repository. `appsettings.json` contains placeholders only.
- Settings come from User Secrets in development and from server configuration in production.
- Uploaded CVs live outside `wwwroot` and are only served after sign-in.
- Google sign-in only accepts email addresses listed in `Authentication:AllowedEmails`.

## Author

**Mahmoud Samir** - Full Stack .NET Developer
