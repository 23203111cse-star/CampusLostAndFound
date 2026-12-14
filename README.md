# Campus Lost and Found

ASP.NET Core MVC application for managing campus lost-and-found items. The solution uses a layered architecture (Web, Application, Domain and Infrastructure), ASP.NET Core Identity, Entity Framework Core and SQLite.

## Requirements

- .NET 9 SDK
- EF Core CLI (`dotnet-ef` 9.x) for database migrations

## Run locally

Open a terminal in the folder containing `CampusLostAndFound.sln`, then run:

```powershell
dotnet restore .\CampusLostAndFound.sln
dotnet build .\CampusLostAndFound.sln
dotnet test .\CampusLostAndFound.sln
dotnet run --project .\CampusLostAndFound.Web\CampusLostAndFound.Web.csproj
```

The development launch profile opens the site at `http://localhost:5001`.

## Database

The app uses SQLite. The database is stored at:

```text
CampusLostAndFound.Web/data/lostandfound.db
```

The application applies the existing EF Core migrations at startup. To apply them manually:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.3
dotnet ef database update --project .\CampusLostAndFound.Infrastructure\CampusLostAndFound.Infrastructure.csproj --startup-project .\CampusLostAndFound.Web\CampusLostAndFound.Web.csproj
```

Do not run `migrations add InitialCreate` on an existing checkout: the initial and subsequent migrations are already included.

## Development admin account

The checked-in `appsettings.Development.json` contains a development-only demo account:

- Email: `admin@campus.local`
- Password: `Admin123$`

Use this account only on a local development database. Change it before sharing the application or using it outside a local development environment.

## Production configuration

Do not use the development credentials in production. Configure the admin password through environment variables or a secret store, for example in PowerShell:

```powershell
$env:Seed__AdminEmail = "admin@your-domain.example"
$env:Seed__AdminPassword = "Use-A-Unique-Strong-Password"
$env:Seed__AdminDisplayName = "Campus Administrator"
$env:ASPNETCORE_ENVIRONMENT = "Production"
dotnet run --project .\CampusLostAndFound.Web\CampusLostAndFound.Web.csproj
```

The production environment uses the exception handler, HSTS and HTTPS redirection. Configure a valid HTTPS endpoint/certificate for deployment.

## Image uploads

- Maximum 5 images per post/edit request.
- Maximum 5 MB per image.
- JPG, PNG and WEBP files are accepted after checking their file signatures.
- Uploaded images are stored under `CampusLostAndFound.Web/wwwroot/uploads/items`.

## Privacy and access

- Claim details are visible only to the claimant and Admin/Staff.
- The public delivery page shows item and return-date information only.
- Contact details, verification notes and delivery proof remain in the staff-only delivery records.

## Git

Build output, local SQLite databases, user-uploaded images and IDE-specific files are excluded through `.gitignore`. Keep database backups separately and do not commit real user records or credentials.
