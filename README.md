# QuizApp.Clean

QuizApp.Clean is an ASP.NET Core MVC application for creating and taking timed quizzes. It is organized using Clean Architecture, keeping the domain, application logic, infrastructure, and web presentation in separate projects.

## Features

- Register, sign in, and manage an authenticated quiz account
- Create, edit, publish, archive, reopen, and remove quizzes
- Add and edit multiple-choice, true/false, and short-answer questions
- Set quiz difficulty, time limits, and question points
- Take active quizzes, receive automatically graded results, and review attempt history
- View a paginated dashboard of quiz and attempt activity

## Technology

- .NET 10 and ASP.NET Core MVC with Razor views
- Entity Framework Core 10 and SQL Server
- ASP.NET Core Identity and JWT-based authentication
- FluentValidation
- xUnit and Moq

## Architecture

The solution is split into four projects:

| Project | Responsibility |
| --- | --- |
| `Domain` | Quiz and attempt entities, enums, and domain rules |
| `Application` | Use cases, DTOs, validation, and application interfaces |
| `Infrastructure` | SQL Server persistence, repositories, Identity, and authentication services |
| `Presentation` | ASP.NET Core MVC application, controllers, and Razor views |

The web project depends on Application and Infrastructure; Infrastructure implements persistence and service interfaces defined by the inner layers.

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server. The included design-time EF Core context factory is configured for SQL Server LocalDB (`(localdb)\\mssqllocaldb`), which is available with LocalDB on Windows.
- Entity Framework Core CLI (`dotnet-ef`) version 10

The repository root contains `src/QuizApp.slnx`; run the commands below from the repository root.

### Configure the application

The application requires a database connection string and a JWT signing secret. In Development, store both in .NET User Secrets for the Presentation project:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=QuizAppClean;Trusted_Connection=True;TrustServerCertificate=True;" --project src/src/Presentation/QuizApp.Presentation.csproj
dotnet user-secrets set "JwtSettings:Secret" "<your-long-random-signing-secret>" --project src/src/Presentation/QuizApp.Presentation.csproj
```

Replace the JWT placeholder with a securely generated secret; do not commit secrets to source control. The JWT issuer and audience default to `QuizApp` and `QuizAppClient` in `appsettings.json`.

For production, provide the same settings through a secret manager or environment variables:

```text
ConnectionStrings__DefaultConnection
JwtSettings__Secret
```

The design-time context factory currently uses its configured LocalDB connection string when running EF Core tooling. If you use a different SQL Server instance, update `ApplicationDbContextFactory` so migrations target that instance as well.

### Create or update the database

Install the EF Core CLI if needed, then apply the existing migrations:

```bash
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef database update \
  --project src/src/Infrastructure/QuizApp.Infrastructure.csproj \
  --startup-project src/src/Presentation/QuizApp.Presentation.csproj
```

If `dotnet-ef` is already installed, update it to version 10 instead of installing it again.

### Run the web app

```bash
dotnet run --project src/src/Presentation/QuizApp.Presentation.csproj
```

With the included HTTPS launch profile, open [https://localhost:7042](https://localhost:7042). You can also use the HTTP profile at [http://localhost:5257](http://localhost:5257).

## Run the tests

Run all unit test projects from the repository root:

```bash
dotnet test src/QuizApp.slnx
```

The tests cover the Domain, Application, Infrastructure, and Presentation projects.

## Repository layout

```text
src/
├── QuizApp.slnx
├── src/
│   ├── Application/
│   ├── Domain/
│   ├── Infrastructure/
│   └── Presentation/
└── tests/
    ├── QuizApp.Application.UnitTests/
    ├── QuizApp.Domain.UnitTests/
    ├── QuizApp.Infrastructure.UnitTests/
    └── QuizApp.Presentation.UnitTests/
```
